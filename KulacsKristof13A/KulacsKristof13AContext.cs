using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KulacsKristof13A
{
    public partial class KulacsKristof13AContext : DbContext
    {
        public KulacsKristof13AContext()
        {
        }
        public KulacsKristof13AContext(DbContextOptions<KulacsKristof13AContext> options)
            : base(options)
        {
        }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<Mountain> Mountains { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySQL("host=localhost;database=hiking_routes;user id=root;pwd=;");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("Montains");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("name");
            });
            modelBuilder.Entity<Mountain>(entity =>
            {
                entity.ToTable("Routes");
                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.Place)
                    .HasMaxLength(50)
                    .HasColumnName("place");
                entity.Property(e => e.Start)
                    .HasMaxLength(50)
                    .HasColumnName("start");
                entity.Property(e => e.End)
                    .HasMaxLength(50)
                    .HasColumnName("end");
                entity.Property(e => e.Lenght).HasColumnName("lenght");
                entity.Property(e => e.Ascent).HasColumnName("ascent");
                entity.Property(e => e.Difficulty).HasColumnName("difficulty");
            });
            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

    }
}
