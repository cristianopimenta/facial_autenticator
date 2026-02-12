using FacialCDP.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace FacialCDP.Infrastructure.Persistence.Mappings
{
    public class TotenMap : IEntityTypeConfiguration<Toten>
    {
        public void Configure(EntityTypeBuilder<Toten> builder)
        {
            builder.ToTable("Totens");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Descricao)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(t => t.Tipo)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(t => t.TiposSincronizados)
                .HasMaxLength(50);
        }
    }
}
