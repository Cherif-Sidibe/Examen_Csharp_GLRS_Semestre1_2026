using Microsoft.EntityFrameworkCore;
using Models;

namespace Data
{
    public class GesInsDbContext : DbContext
    {
        public GesInsDbContext(DbContextOptions<GesInsDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySql("Server=localhost;Port=3306;Database=GesInscription;User=root;Password=241205;",
                    new MySqlServerVersion(new Version(9, 4, 0)));
            }
        }

        public DbSet<AnneScolaire> AnneScolaires { get; set; }
        public DbSet<Classe> Classes { get; set; }
        public DbSet<Etudiant> Etudiants { get; set; }
        public DbSet<Inscription> Inscriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Etudiant>(entity =>
            {
                entity.ToTable("Etudiants");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Matricule).HasMaxLength(50);
                entity.Property(e => e.Nom).HasMaxLength(100);
                entity.Property(e => e.Prenom).HasMaxLength(100);
            });

            modelBuilder.Entity<Classe>(entity =>
            {
                entity.ToTable("Classes");
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Code).HasMaxLength(50);
                entity.Property(c => c.Libelle).HasMaxLength(100);
            });

            modelBuilder.Entity<AnneScolaire>(entity =>
            {
                entity.ToTable("AnneScolaires");
                entity.HasKey(a => a.Id);
                entity.Property(a => a.Code).HasMaxLength(50);
                entity.Property(a => a.Libelle).HasMaxLength(100);
            });

            modelBuilder.Entity<Inscription>(entity =>
            {
                entity.ToTable("Inscriptions");
                entity.HasKey(i => i.Id);

                entity.HasOne(i => i.Etudiant)
                    .WithMany(e => e.Inscriptions)
                    .HasForeignKey(i => i.EtudiantId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(i => i.Classe)
                    .WithMany(c => c.Inscriptions)
                    .HasForeignKey(i => i.ClasseId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(i => i.AnneScolaire)
                    .WithMany(a => a.Inscriptions)
                    .HasForeignKey(i => i.AnneScolaireId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}