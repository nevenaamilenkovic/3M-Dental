using _3M_Dental_App.Data;
using _3M_Dental_App.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace _3M_Dental_App.Services
{
    public class TerminService:ITerminService
    {
        public List<Termin> GetZaPacijenta(int pacijentId)
        {
            using var db = new DentalContext();
            return db.Termini
                .AsNoTracking()
                .Where(t => t.PacijentId == pacijentId)
                .OrderBy(t => t.Pocetak)
                .ToList();
        }


        public List<Termin> GetZaDan(DateTime dan)
        {
            var od = dan.Date;
            var doo = od.AddDays(1);
            using var db = new DentalContext();
            return db.Termini
                .AsNoTracking()
                .Include(t => t.Pacijent)
                .Where(t => t.Pocetak >= od && t.Pocetak < doo)
                .OrderBy(t => t.Pocetak)
                .ToList();
        }


        public void Zakazi(Termin t)
        {
            if(t.TrajanjeMin < 5 || t.TrajanjeMin > 480)
            {
                throw new PoslovnaGreskaException("Termin mora trajati najmanje 5 minuta, a najvise 8 sati");
            }

            using var db = new DentalContext();

            if (!db.Pacijenti.Any(p => p.Id == t.PacijentId))
                throw new PoslovnaGreskaException("Izabrani pacijent ne postoji");

            var noviKraj = t.Kraj();

            //dva termina se poklapaju ako jedan pocinje pre nego sto se drugi zavrsi
            //ovo ume da napravi problem
            bool preklapa = db.Termini.Any(x =>
                    x.Id != t.Id &&
                    x.Pocetak < noviKraj &&
                    t.Pocetak < x.Pocetak.AddMinutes(x.TrajanjeMin));

            if (preklapa)
                throw new PoslovnaGreskaException("U tom terminu je već zakazan drugi pacijent.");

            t.Pacijent = null;
            if (t.Id == 0)
                db.Termini.Add(t);
            else
                db.Termini.Update(t);

            db.SaveChanges();
        }


        public void Otkazi(int id)
        {
            using var db = new DentalContext();
            var t = db.Termini.Find(id)
                ?? throw new PoslovnaGreskaException("Termin više ne postoji.");
            db.Termini.Remove(t);
            db.SaveChanges();
        }
    }
}
