using ECommerce.Domain.Entities.ProductModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Presistence.Data.Configurations
{
    internal class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(p => p.Name)
                   .IsRequired()
                   .HasMaxLength(200);
            builder.Property(p => p.Description)
                     .HasMaxLength(500);
            builder.Property(p=>p.PictureUrl)
                .HasMaxLength(200);
            builder.Property(p => p.Price)
                   .HasPrecision(18,2);

            // Relationships Fluent API

            builder.HasOne(p => p.ProductType)
                   .WithMany()
                   .HasForeignKey(p => p.ProductTypeId);

            builder.HasOne(P=>P.ProductBrand)
                   .WithMany()
                   .HasForeignKey(p => p.ProductBrandId);



        }
    }
}
