using Microsoft.EntityFrameworkCore;
using RealEstate.Domain.Entities;
using System;

namespace RealEstate.Infrastructure.Data
{
    public class RealEstateDbContext : DbContext
    {
        public RealEstateDbContext(DbContextOptions<RealEstateDbContext> options) : base(options) { }

        public DbSet<Owner> Owners { get; set; }
        public DbSet<Property> Properties { get; set; }
        public DbSet<PropertyImage> PropertyImages { get; set; }
        public DbSet<PropertyTrace> PropertyTraces { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        // Método de instancia para insertar datos iniciales solo si no existen
        public void SeedInitialData()
        {
            // Owners
            if (!Owners.Any())
            {
                Owners.AddRange(
                    new Owner { Name = "John Doe", Address = "123 Main St", Photo = "https://randomuser.me/api/portraits/men/1.jpg", Birthday = new DateTime(1975, 5, 12) },
                    new Owner { Name = "Jane Smith", Address = "456 Oak Ave", Photo = "https://randomuser.me/api/portraits/women/2.jpg", Birthday = new DateTime(1982, 8, 23) },
                    new Owner { Name = "Carlos Ruiz", Address = "789 Pine Rd", Photo = "https://randomuser.me/api/portraits/men/3.jpg", Birthday = new DateTime(1968, 3, 17) },
                    new Owner { Name = "Anna Müller", Address = "321 Maple Blvd", Photo = "https://randomuser.me/api/portraits/women/4.jpg", Birthday = new DateTime(1979, 11, 5) },
                    new Owner { Name = "Linda Lee", Address = "654 Elm St", Photo = "https://randomuser.me/api/portraits/women/5.jpg", Birthday = new DateTime(1985, 2, 28) }
                );
                SaveChanges();
            }

            // Properties
            if (!Properties.Any())
            {
                Properties.AddRange(
                    new Property { Name = "Sunset Villa", Address = "100 Ocean Drive", Price = 250000m, CodeInternal = "SV100", Year = 1995, IdOwner = 1 },
                    new Property { Name = "Mountain Retreat", Address = "200 Hilltop Rd", Price = 320000m, CodeInternal = "MR200", Year = 1998, IdOwner = 2 },
                    new Property { Name = "Urban Loft", Address = "300 City Ave", Price = 180000m, CodeInternal = "UL300", Year = 1992, IdOwner = 3 },
                    new Property { Name = "Country House", Address = "400 Country Lane", Price = 210000m, CodeInternal = "CH400", Year = 1996, IdOwner = 4 },
                    new Property { Name = "Lakeview Cabin", Address = "500 Lakeview Dr", Price = 275000m, CodeInternal = "LC500", Year = 1999, IdOwner = 5 }
                );
                SaveChanges();
            }

            // PropertyImages
            if (!PropertyImages.Any())
            {
                PropertyImages.AddRange(
                    new PropertyImage { IdProperty = 1, File = new byte[] { 1, 2, 3, 4 }, Enabled = true },
                    new PropertyImage { IdProperty = 2, File = new byte[] { 5, 6, 7, 8 }, Enabled = true },
                    new PropertyImage { IdProperty = 3, File = new byte[] { 9, 10, 11, 12 }, Enabled = true },
                    new PropertyImage { IdProperty = 4, File = new byte[] { 13, 14, 15, 16 }, Enabled = true },
                    new PropertyImage { IdProperty = 5, File = new byte[] { 17, 18, 19, 20 }, Enabled = true }
                );
                SaveChanges();
            }

            // PropertyTraces
            if (!PropertyTraces.Any())
            {
                PropertyTraces.AddRange(
                    new PropertyTrace { DateSale = new DateTime(1992, 3, 15), Name = "Venta inicial", Value = 250000m, Tax = 5000m, IdProperty = 1 },
                    new PropertyTrace { DateSale = new DateTime(1996, 7, 22), Name = "Reventa", Value = 320000m, Tax = 6400m, IdProperty = 2 },
                    new PropertyTrace { DateSale = new DateTime(1998, 11, 5), Name = "Venta especial", Value = 180000m, Tax = 3600m, IdProperty = 3 },
                    new PropertyTrace { DateSale = new DateTime(1999, 2, 28), Name = "Venta familiar", Value = 210000m, Tax = 4200m, IdProperty = 4 },
                    new PropertyTrace { DateSale = new DateTime(1995, 5, 12), Name = "Venta premium", Value = 275000m, Tax = 5500m, IdProperty = 5 }
                );
                SaveChanges();
            }
        }
    }
}