using System.Collections.Generic;
using Comercio.Models;
using Microsoft.EntityFrameworkCore;

namespace Comercio.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Tablas
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Factura> Facturas { get; set; }
        public DbSet<FacturaDetalle> FacturaDetalles { get; set; }
        public DbSet<SerieFacturacion> SeriesFacturacion { get; set; }
        public DbSet<LogAEAT> LogsAEAT { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relación 1:N entre Factura y FacturaDetalle
            modelBuilder.Entity<FacturaDetalle>()
                .HasOne(d => d.Factura)
                .WithMany(f => f.Detalles)
                .HasForeignKey(d => d.FacturaId);

            // Relación 1:N entre Cliente y Factura
            modelBuilder.Entity<Factura>()
                .HasOne(f => f.Cliente)
                .WithMany(c => c.Facturas)
                .HasForeignKey(f => f.ClienteId);

            // Relación 1:N entre Producto y FacturaDetalle
            modelBuilder.Entity<FacturaDetalle>()
                .HasOne(d => d.Producto)
                .WithMany()
                .HasForeignKey(d => d.ProductoId);

            // Relación 1:N entre Factura y LogAEAT
            modelBuilder.Entity<LogAEAT>()
                .HasOne(l => l.Factura)
                .WithMany()
                .HasForeignKey(l => l.FacturaId);

            // Clave única para el número de factura
            modelBuilder.Entity<Factura>()
                .HasIndex(f => f.NumeroFactura)
                .IsUnique();
        }
    }
}
