using _3M_Dental_App.Data;
using _3M_Dental_App.Helpers;
using _3M_Dental_App.Models;
using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;

namespace _3M_Dental_App.Services
{
    public class KorisnikService : IKorisnikService
    {
        public Korisnik? Prijavi(string korisnickoIme, string lozinka)
        {
            using var db = new DentalContext();
            var k = db.Korisnici.AsNoTracking()
                .FirstOrDefault(x => x.KorisnickoIme == korisnickoIme.Trim());

            if (k == null || !LozinkaHelper.Proveri(lozinka, k.HesLozinke))
                return null;

            return k;
        }

        public void Dodaj(string korisnickoIme, string lozinka, Uloga uloga)
        {
            korisnickoIme = korisnickoIme?.Trim() ?? "";
            if (korisnickoIme.Length == 0)
                throw new PoslovnaGreskaException("Korisnicko ime je obavezno");
            if (string.IsNullOrEmpty(lozinka) || lozinka.Length < 6)
                throw new PoslovnaGreskaException("Lozinka mora imati najmanje 6 znakova");

            using var db = new DentalContext();
            if (db.Korisnici.Any(k => k.KorisnickoIme == korisnickoIme))
                throw new PoslovnaGreskaException("Korisnicko ime je vec zauzeto");

            db.Korisnici.Add(new Korisnik
            {
                KorisnickoIme = korisnickoIme,
                HesLozinke = LozinkaHelper.Hesiraj(lozinka),
                Uloga = uloga
            });
            db.SaveChanges();
        }

        //jer pri prvom pokretanju baza nema korisnika, pa niko ne bi mogao da se prijavi
        public void NapraviPodrazumevanogAdminaAkoNema()
        {
            using var db = new DentalContext();
            if (db.Korisnici.Any()) return;
            Dodaj("admin", "admin123", Uloga.Administrator);
        }
    }
}
