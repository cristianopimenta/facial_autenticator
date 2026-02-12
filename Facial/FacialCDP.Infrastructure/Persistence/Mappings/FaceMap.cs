using FacialCDP.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace FacialCDP.Infrastructure.Persistence.Mappings
{
    public class FaceMap : IEntityTypeConfiguration<Face>
    {
        public void Configure(EntityTypeBuilder<Face> builder)
        {
            builder.ToTable("Faces");

            builder.HasKey(f => f.Id);

            builder.Property(f => f.SyncError)
                .IsRequired();

            builder.Property(f => f.Template)
                .IsRequired()
                .HasColumnType("varbinary(max)");
        }
    }
}
