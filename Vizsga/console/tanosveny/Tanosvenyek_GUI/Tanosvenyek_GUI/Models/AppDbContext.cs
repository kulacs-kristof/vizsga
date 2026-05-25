using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Tanosvenyek_GUI.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Telepule> Telepules { get; set; }

    public virtual DbSet<Ut> Uts { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySQL("server=localhost;port=3306;database=tanosveny;user=root;password=;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Telepule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("telepules");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Nev)
                .HasMaxLength(100)
                .HasColumnName("nev");
        });

        modelBuilder.Entity<Ut>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("ut");

            entity.HasIndex(e => e.Telepulesid, "fk_ut_telepules");

            entity.Property(e => e.Allomas)
                .HasColumnType("int(11)")
                .HasColumnName("allomas");
            entity.Property(e => e.Azon)
                .HasColumnType("int(11)")
                .HasColumnName("azon");
            entity.Property(e => e.Hossz)
                .HasPrecision(10)
                .HasColumnName("hossz");
            entity.Property(e => e.Ido)
                .HasPrecision(10)
                .HasColumnName("ido");
            entity.Property(e => e.Nev)
                .HasMaxLength(100)
                .HasColumnName("nev");
            entity.Property(e => e.Telepulesid)
                .HasColumnType("int(11)")
                .HasColumnName("telepulesid");
            entity.Property(e => e.Vezetes)
                .HasColumnType("bit(1)")
                .HasColumnName("vezetes");

            entity.HasOne(d => d.Telepules).WithMany()
                .HasForeignKey(d => d.Telepulesid)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_ut_telepules");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
