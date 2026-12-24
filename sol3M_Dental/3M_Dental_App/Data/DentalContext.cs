using _3M_Dental_App.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace _3M_Dental_App.Data
{
    public class DentalContext:DbContext
    {

        public DbSet<Pacijent> Pacijenti => Set<Pacijent>();
        public DbSet<Termin> Termini=> Set<Termin>();
        public DbSet<Intervencija> Intervencije => Set<Intervencija>();
        public DbSet<ZubStatus> ZubStatusi => Set<ZubStatus>();
        public DbSet<Korisnik> Korisnici => Set<Korisnik>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=localhost;Database=3M_Dental;Trusted_Connection=True;TrustServerCertificate=True");
            }
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //1:m pacijent-termin, kaskadno
            modelBuilder.Entity<Pacijent>()
                .HasMany(p => p.Termini).WithOne(t => t.Pacijent)
                .HasForeignKey(t => t.PacijentId)
                .OnDelete(DeleteBehavior.Cascade);


            //1:m pacijent-intervencija
            modelBuilder.Entity<Pacijent>()
                .HasMany(p => p.Intervencije).WithOne(i => i.Pacijent)
                .HasForeignKey(i => i.PacijentId)
                .OnDelete(DeleteBehavior.Cascade);



            //1:m pacijent-zubStatus
            modelBuilder.Entity<Pacijent>()
                .HasMany(p => p.ZubStatusi).WithOne(z => z.Pacijent)
                .HasForeignKey(z => z.PacijentId)
                .OnDelete(DeleteBehavior.Cascade);

            //jedan zapis po zubu za svakog pacijente
            modelBuilder.Entity<ZubStatus>()
                .HasIndex(z => new { z.PacijentId, z.BrojZuba }).IsUnique();

            //korisnicko ime mora da bude jedinstveno
            modelBuilder.Entity<Korisnik>()
                .HasIndex(k => k.KorisnickoIme).IsUnique();
        }
    
    }
}
