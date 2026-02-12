using FacialCDP.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace FacialCDP.Infrastructure.Persistence.Mappings
{
    public class PessoaMap : IEntityTypeConfiguration<Pessoa>
    {
        public void Configure(EntityTypeBuilder<Pessoa> builder)
        {
            builder.ToTable("Pessoas");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Nome)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(p => p.Tipo)
                .HasMaxLength(10);

            builder.Property(p => p.Cpf)
                .HasMaxLength(14);

            builder.HasMany(p => p.Faces)
                .WithOne()
                .HasForeignKey("PessoaId");
        }
    }
}
