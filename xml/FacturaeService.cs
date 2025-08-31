using Comercio.Dtos;
using Comercio.Helpers;
using Comercio.Models;
using FirmaXadesNetCore;
using FirmaXadesNetCore.Crypto;
using FirmaXadesNetCore.Signature.Parameters;
using System;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Xml;
using System.Xml.Schema;

namespace Comercio
{
    public class FacturaeService
    {
        public static FacturaeValidationResult ValidarFacturae(string xmlPath, string xsdPath)
        {
            var result = new FacturaeValidationResult();

            var settings = new XmlReaderSettings
            {
                ValidationType = ValidationType.Schema
            };

            // Cargar el esquema oficial de Facturae 3.2.2
            settings.Schemas.Add("http://www.facturae.es/Facturae/2009/v3.2.2/Facturae", xsdPath);
            settings.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
            settings.ValidationFlags |= XmlSchemaValidationFlags.ProcessIdentityConstraints;
            settings.ValidationFlags |= XmlSchemaValidationFlags.ProcessSchemaLocation;

            settings.ValidationEventHandler += (sender, e) =>
            {
                string msg = $"[Nivel: {e.Severity}] {e.Message}";
                result.Errores.Add(msg);
            };

            using (var reader = XmlReader.Create(xmlPath, settings))
            {
                while (reader.Read()) ; // Recorre todo el XML y dispara validaciones
            }

            result.IsValid = result.Errores.Count == 0;
            return result;
        }

        public void GenerarYFirmar(Factura factura)
        {
            // 1️⃣ Generar XML de Facturae
            string xmlFacturae = FacturaeGenerator.GenerarFacturae(factura);
            File.WriteAllText("facturae.xml", xmlFacturae);

            // 2️⃣ Validar XML contra XSD
            FacturaeValidationResult validationResult = ValidarFacturae("facturae.xml", "Schemas/Facturaev3_2_2.xsd");

            if (!validationResult.IsValid)
                throw new Exception("Facturae inválido:\n" + string.Join("\n", validationResult.Errores));

            // 3️⃣ Cargar certificado y crear Signer
            var cert = new X509Certificate2("certificado.pfx", "passwordCertificado");
            var signer = new Signer(cert);

            // 4️⃣ Configurar parámetros de firma
            var parametros = new SignatureParameters
            {
                SignaturePolicyInfo = new SignaturePolicyInfo
                {
                    PolicyIdentifier = "http://www.facturae.es/politica_de_firma_formato_facturae/Facturae/3.1/politica.xml",
                    PolicyHash = "Ohixl6upD6av8N7pEvDABhEL6hM=",
                    PolicyUri = "http://www.facturae.es/Politica_de_firma_formato_Facturae/Facturae/3.1/politica.xml"
                },
                SigningDate = DateTime.Now,
                SignaturePackaging = SignaturePackaging.ENVELOPED,
                DataFormat = new DataFormat { MimeType = "text/xml" },
                Signer = signer
            };

            // 5️⃣ Firmar el XML
            var xadesService = new XadesService();
            using (var msIn = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(xmlFacturae)))
            {
                var signedDoc = xadesService.Sign(msIn, parametros);

                // 6️⃣ Guardar XML firmado en carpeta de pruebas
                string testFolder = "FacturasEnviadas";
                if (!Directory.Exists(testFolder)) Directory.CreateDirectory(testFolder);

                string signedPath = Path.Combine(testFolder, $"factura_{factura.FacturaId}_firmada.xml");
                signedDoc.Document.Save(signedPath);

                // 7️⃣ Validar firma digital
                using (var fs = File.OpenRead(signedPath))
                {
                    var loadedDocs = xadesService.Load(fs);
                    if (loadedDocs.Length == 0)
                        throw new Exception("No se cargó ningún documento de firma.");

                    var validationResultFirma = xadesService.Validate(loadedDocs[0]);

                    if (!validationResultFirma.IsValid)
                        throw new Exception("❌ La firma XAdES-BES no es válida.");

                    Console.WriteLine("✅ Firma XAdES-BES válida según política Facturae");
                }

                // 8️⃣ Simular envío
                Console.WriteLine($"Simulando envío de factura: {signedPath}");
                var xml = File.ReadAllText(signedPath);
                Console.WriteLine($"Primeros 200 caracteres del XML:\n{xml.Substring(0, Math.Min(xml.Length, 200))}...");
            }
        }
    }
}
