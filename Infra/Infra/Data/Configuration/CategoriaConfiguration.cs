using Infra.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infra.Infra.Data.Configuration;

public class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        builder.ToTable("Categorias");

        builder.HasKey(c => c.Id).HasName("PK_Categorias");

        builder.Property(c => c.Nome).HasColumnType("NVARCHAR(100)").IsRequired();
        builder.HasIndex(c => c.Nome).IsUnique().HasDatabaseName("IX_Categorias_Nome");

        builder.Property(c => c.Ativa).HasColumnType("bit").HasDefaultValue(true);
    }
}