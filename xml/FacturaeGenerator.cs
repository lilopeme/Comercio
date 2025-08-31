using System;
using System.IO;
using System.Xml;
using Comercio.Models;
using System.Linq;

namespace Comercio.Helpers
{
    public static class FacturaeGenerator
    {
        public static string GenerarFacturae(Factura factura)
        {
            var settings = new XmlWriterSettings
            {
                Indent = true,
                Encoding = System.Text.Encoding.UTF8
            };

            using (var ms = new MemoryStream())
            using (var writer = XmlWriter.Create(ms, settings))
            {
                writer.WriteStartDocument();
                writer.WriteStartElement("fe", "Facturae", "http://www.facturae.es/Facturae/2009/v3.2.2/Facturae");

                // =================== CABECERA ===================
                writer.WriteStartElement("FileHeader");
                writer.WriteElementString("SchemaVersion", "3.2.2");
                writer.WriteElementString("Modality", "I"); // I: Individual
                writer.WriteElementString("InvoiceIssuerType", "EM"); // EM: Emisor
                writer.WriteEndElement(); // FileHeader

                // =================== PARTES ===================
                writer.WriteStartElement("Parties");

                // ----- Emisor -----
                writer.WriteStartElement("SellerParty");
                writer.WriteStartElement("TaxIdentification");
                writer.WriteElementString("PersonTypeCode", "J"); // Jurídica
                writer.WriteElementString("ResidenceTypeCode", "R"); // Residente
                writer.WriteElementString("TaxIdentificationNumber", "B12345678");
                writer.WriteEndElement(); // TaxIdentification
                writer.WriteStartElement("LegalEntity");
                writer.WriteElementString("CorporateName", "Mi Empresa S.L.");
                writer.WriteStartElement("AddressInSpain");
                writer.WriteElementString("Address", "Calle Ejemplo 123");
                writer.WriteElementString("PostCode", "28001");
                writer.WriteElementString("Town", "Madrid");
                writer.WriteElementString("Province", "Madrid");
                writer.WriteElementString("CountryCode", "ESP");
                writer.WriteEndElement(); // AddressInSpain
                writer.WriteEndElement(); // LegalEntity
                writer.WriteEndElement(); // SellerParty

                // ----- Cliente -----
                writer.WriteStartElement("BuyerParty");
                writer.WriteStartElement("TaxIdentification");
                writer.WriteElementString("PersonTypeCode", "F"); // Física
                writer.WriteElementString("ResidenceTypeCode", "R");
                writer.WriteElementString("TaxIdentificationNumber", factura.Cliente.NIF ?? "00000000A");
                writer.WriteEndElement(); // TaxIdentification
                writer.WriteStartElement("Individual");
                writer.WriteElementString("Name", factura.Cliente.Nombre);
                writer.WriteElementString("FirstSurname", "");
                writer.WriteElementString("SecondSurname", "");
                writer.WriteStartElement("AddressInSpain");
                writer.WriteElementString("Address", factura.Cliente.Direccion ?? "Desconocida");
                writer.WriteElementString("PostCode", "00000");
                writer.WriteElementString("Town", factura.Cliente.Ciudad ?? "");
                writer.WriteElementString("Province", factura.Cliente.Provincia ?? "");
                writer.WriteElementString("CountryCode", factura.Cliente.Pais ?? "ESP");
                writer.WriteEndElement(); // AddressInSpain
                writer.WriteEndElement(); // Individual
                writer.WriteEndElement(); // BuyerParty

                writer.WriteEndElement(); // Parties

                // =================== FACTURA ===================
                writer.WriteStartElement("Invoices");
                writer.WriteStartElement("Invoice");

                writer.WriteElementString("InvoiceNumber", factura.NumeroFactura);
                writer.WriteElementString("InvoiceSeriesCode", "A");
                writer.WriteElementString("InvoiceDocumentType", "FC");
                writer.WriteElementString("InvoiceClass", "OO"); // Original

                writer.WriteElementString("InvoiceIssueDate", factura.Fecha.ToString("yyyy-MM-dd"));

                // ---- Totales ----
                writer.WriteElementString("TotalGrossAmount", factura.Subtotal.ToString("F2").Replace(",", "."));
                writer.WriteElementString("TotalTaxOutputs", factura.IVA.ToString("F2").Replace(",", "."));
                writer.WriteElementString("InvoiceTotal", factura.Total.ToString("F2").Replace(",", "."));

                // ---- Impuestos ----
                writer.WriteStartElement("TaxesOutputs");
                var gruposIVA = factura.Detalles
                    .GroupBy(d => d.IVA)
                    .Select(g => new
                    {
                        Tipo = g.Key,
                        Base = g.Sum(d => d.Cantidad * d.PrecioUnitario),
                        Cuota = g.Sum(d => d.TotalLinea) - g.Sum(d => d.Cantidad * d.PrecioUnitario)
                    });

                foreach (var iva in gruposIVA)
                {
                    writer.WriteStartElement("Tax");
                    writer.WriteElementString("TaxTypeCode", "01"); // IVA
                    writer.WriteElementString("TaxRate", iva.Tipo.ToString("F2").Replace(",", "."));
                    writer.WriteElementString("TaxableBase", iva.Base.ToString("F2").Replace(",", "."));
                    writer.WriteElementString("TaxAmount", iva.Cuota.ToString("F2").Replace(",", "."));
                    writer.WriteEndElement(); // Tax
                }
                writer.WriteEndElement(); // TaxesOutputs

                // ---- Líneas de detalle ----
                writer.WriteStartElement("Items");
                foreach (var d in factura.Detalles)
                {
                    writer.WriteStartElement("InvoiceLine");
                    writer.WriteElementString("ItemDescription", d.Producto.Descripcion);
                    writer.WriteElementString("Quantity", d.Cantidad.ToString("F2").Replace(",", "."));
                    writer.WriteElementString("UnitOfMeasure", "01"); // Unidad
                    writer.WriteElementString("UnitPriceWithoutTax", d.PrecioUnitario.ToString("F2").Replace(",", "."));
                    writer.WriteElementString("TotalCost", (d.Cantidad * d.PrecioUnitario).ToString("F2").Replace(",", "."));

                    // IVA por línea
                    writer.WriteStartElement("TaxesOutputs");
                    writer.WriteStartElement("Tax");
                    writer.WriteElementString("TaxTypeCode", "01"); // IVA
                    writer.WriteElementString("TaxRate", d.IVA.ToString("F2").Replace(",", "."));
                    writer.WriteElementString("TaxableBase", (d.Cantidad * d.PrecioUnitario).ToString("F2").Replace(",", "."));
                    writer.WriteElementString("TaxAmount", (d.TotalLinea - (d.Cantidad * d.PrecioUnitario)).ToString("F2").Replace(",", "."));
                    writer.WriteEndElement(); // Tax
                    writer.WriteEndElement(); // TaxesOutputs

                    writer.WriteElementString("GrossAmount", d.TotalLinea.ToString("F2").Replace(",", "."));

                    writer.WriteEndElement(); // InvoiceLine
                }
                writer.WriteEndElement(); // Items

                // ---- Forma de pago ----
                writer.WriteStartElement("PaymentDetails");
                writer.WriteStartElement("Installment");
                writer.WriteElementString("InstallmentDueDate", (factura.FechaPago ?? factura.Fecha).ToString("yyyy-MM-dd"));
                writer.WriteElementString("InstallmentAmount", factura.Total.ToString("F2").Replace(",", "."));
                writer.WriteElementString("PaymentMeans", factura.MetodoPago == "Transferencia" ? "31" : "01"); // 31=Transferencia, 01=Efectivo
                writer.WriteEndElement(); // Installment
                writer.WriteEndElement(); // PaymentDetails

                writer.WriteEndElement(); // Invoice
                writer.WriteEndElement(); // Invoices

                writer.WriteEndElement(); // Facturae
                writer.WriteEndDocument();
                writer.Flush();

                return System.Text.Encoding.UTF8.GetString(ms.ToArray());
            }
        }
    }
}
