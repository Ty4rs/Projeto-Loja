using System;
using System.Collections.Generic;
using Loja.Models;
using Microsoft.EntityFrameworkCore;

namespace Loja.Data;

public partial class Testes1Context : DbContext
{
    public Testes1Context()
    {
    }

    public Testes1Context(DbContextOptions<Testes1Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Produtos> Produtos { get; set; }

    public virtual DbSet<Usuarios> Usuarios { get; set; }

    public virtual DbSet<Vendas> Vendas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.;Database=TESTES1;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Produtos>(entity =>
        {
            entity.HasKey(e => e.ProdutoId).HasName("PK__Produto__9C8800C375D0679D");

            entity.Property(e => e.ProdutoId).HasColumnName("ProdutoID");
            entity.Property(e => e.Estoque).HasDefaultValue(0);
            entity.Property(e => e.NomeProduto)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Preco).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<Usuarios>(entity =>
        {
            entity.HasKey(e => e.UsuarioId).HasName("PK__Usuario__2B3DE798309FF8B2");

            entity.HasIndex(e => e.Email, "UQ__Usuario__A9D10534760C6988").IsUnique();

            entity.Property(e => e.UsuarioId).HasColumnName("UsuarioID");
            entity.Property(e => e.DataCadastro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Vendas>(entity =>
        {
            entity.HasKey(e => e.VendaId).HasName("PK__Venda__8020557B74394527");

            entity.Property(e => e.VendaId).HasColumnName("VendaID");
            entity.Property(e => e.DataVenda)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ProdutoId).HasColumnName("ProdutoID");
            entity.Property(e => e.UsuarioId).HasColumnName("UsuarioID");

            entity.HasOne(d => d.Produto).WithMany(p => p.Vendas)
                .HasForeignKey(d => d.ProdutoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProdutoVenda");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Vendas)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsuarioVenda");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
