using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Settlements_GUI;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<County> Counties { get; set; }

    public virtual DbSet<Settlement> Settlements { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySQL("server=localhost;database=settlements;user=root;pwd=;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<County>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("county");

            entity.Property(e => e.Id)
                .HasColumnType("int(10)")
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(40)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Settlement>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("settlement");

            entity.HasIndex(e => e.CountyId, "FK_settlement_county");

            entity.Property(e => e.Id)
                .HasColumnType("int(10)")
                .HasColumnName("id");
            entity.Property(e => e.Areasize)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("areasize");
            entity.Property(e => e.CountyId)
                .HasColumnType("int(10)")
                .HasColumnName("countyId");
            entity.Property(e => e.Name)
                .HasMaxLength(40)
                .HasColumnName("name");
            entity.Property(e => e.Population)
                .HasDefaultValueSql("'NULL'")
                .HasColumnType("int(10)")
                .HasColumnName("population");
            entity.Property(e => e.Region)
                .HasMaxLength(20)
                .HasDefaultValueSql("'NULL'")
                .HasColumnName("region");

            entity.HasOne(d => d.County).WithMany(p => p.Settlements)
                .HasForeignKey(d => d.CountyId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_settlement_county");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
