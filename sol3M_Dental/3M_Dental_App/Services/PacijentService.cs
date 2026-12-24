using _3M_Dental_App.Data;
using _3M_Dental_App.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace _3M_Dental_App.Services
{
    public class PacijentService:IPacijentService
    {
        private static readonly Regex TelefonRegex = new(@"^\+?[0-9 /-]{6,30}");

        public List<Pacijent> GetAll()
        {
            using var db = new DentalContext();
            return db.Pacijenti
                .AsNoTracking()
                .OrderBy(p => p.Prezime).ThenBy(p => p.Ime)
                .ToList();
        }
        

        public Pacijent? GetById(int id)
        {
            using var db = new DentalContext();
            return db.Pacijenti
                .AsNoTracking()
                .FirstOrDefault(p => p.Id == id);
        }

        //poslovna pravila iz uc2
        private static void Validiraj(Pacijent p)
        {
            p.Ime = p.Ime.Trim() ?? "";
            p.Prezime = p.Prezime.Trim() ?? "";
            p.Telefon = string.IsNullOrWhiteSpace(p.Telefon) ? null : p.Telefon.Trim();

            if(p.Ime.Length == 0 || p.Prezime.Length == 0)
            {
                throw new PoslovnaGreskaException("Ime i prezime pacijenta su obavezni.");
            }

            if (p.Ime.Length > 50 || p.Prezime.Length > 50)
                throw new PoslovnaGreskaException("Ime i prezime mogu sadrzati po 50 karaktera najvise");

            if (p.DatumRodjenja.Date > DateTime.Today)
                throw new PoslovnaGreskaException("Datum rodjenja ne moze biti u buducnosti");

            if (p.Telefon != null && !TelefonRegex.IsMatch(p.Telefon))
                throw new PoslovnaGreskaException("Broj telefona nije ispravan");
        }

        public void Add(Pacijent p)
        {
            Validiraj(p);
            using var db = new DentalContext();
            db.Pacijenti.Add(p);
            db.SaveChanges();
        }

        public void Update(Pacijent p)
        {
            Validiraj(p);

            using var db = new DentalContext();
            var postojeci = db.Pacijenti.Find(p.Id)
                ?? throw new PoslovnaGreskaException("Pacijent vise ne postoji u bazi.");

            postojeci.Ime = p.Ime;
            postojeci.Prezime = p.Prezime;
            postojeci.DatumRodjenja = p.DatumRodjenja;
            postojeci.Telefon = p.Telefon;
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            using var db = new DentalContext();
            var p = db.Pacijenti.Find(id)
                ?? throw new PoslovnaGreskaException("Pacijent vise ne postoji u bazi.");

            db.Pacijenti.Remove(p);//uklanjaju se statusi zuba, intervencije i termini odmah po brisanju pacijenta!!
            db.SaveChanges();
        }
    }
}
