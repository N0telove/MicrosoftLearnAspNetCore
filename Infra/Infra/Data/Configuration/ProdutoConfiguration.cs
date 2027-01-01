using Infra.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infra.Infra.Data.Configuration;

public class ProdutoConfiguration : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> builder)
    {
        builder.ToTable("Produtos", t =>
        {
            t.HasCheckConstraint("CK_Produtos_Preco", "[Preco] > 0");
            t.HasCheckConstraint("CK_Produtos_Estoque", "[Estoque] >= 0");
        });

        builder.HasKey(p => p.Id).HasName("PK_Produtos");

        builder.Property(p => p.Sku).HasColumnType("NVARCHAR(40)").HasMaxLength(40).IsRequired();
        builder.HasIndex(p => p.Sku).IsUnique().HasDatabaseName("IX_Produtos_Sku");

        builder.Property(p => p.Nome).HasColumnType("NVARCHAR(100)").HasMaxLength(100).IsRequired();
        builder.HasIndex(p => p.Nome).HasDatabaseName("IX_Produtos_Nome");

        builder.Property(p => p.Preco).HasColumnType("DECIMAL(10, 2)");

        builder.Property(p => p.Estoque).HasColumnType("INT").HasDefaultValue(0);

        builder.HasOne(p => p.Categoria)
            .WithMany(c => c.Produtos)
            .HasForeignKey(p => p.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_Categoria_Produto");
    }
}