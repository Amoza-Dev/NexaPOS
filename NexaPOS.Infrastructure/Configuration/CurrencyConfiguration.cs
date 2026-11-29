using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NexaPOS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace NexaPOS.Infrastructure.Configuration
{
    internal class CurrencyConfiguration : IEntityTypeConfiguration<Currency>
    {
        public void Configure(EntityTypeBuilder<Currency> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Code).IsRequired().HasMaxLength(10);
            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Symbol).IsRequired().HasMaxLength(10);

            // ناوازەبوونی کۆدی دراو
            builder.HasIndex(c => c.Code).IsUnique();

            // دڵنیابوونەوە لەوەی تەنها یەک دراو دەکرێتە IsBase = true
            builder.HasIndex(x => x.IsBaseCurrency)
                   .IsUnique()
                   .HasFilter("[IsBaseCurrency] = 1");
        }
    }
}
