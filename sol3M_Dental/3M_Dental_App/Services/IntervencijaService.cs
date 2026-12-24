using _3M_Dental_App.Data;
using _3M_Dental_App.Helpers;
using _3M_Dental_App.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace _3M_Dental_App.Services
{
    public class IntervencijaService : IIntervencijaService
    {
        public List<Intervencija> GetZaPacijenta(int pacijentId)
        {
            using var db = new DentalContext();
            return db.Intervencije.AsNoTracking()
                .Where(i => i.PacijentId == pacijentId)
                .OrderByDescending(i => i.Datum)
                .ToList();
        }

        public void Add(Intervencija i)
        {
            i.Opis = i.Opis?.Trim() ?? "";

            if (!FdiHelper.JeIspravanBroj(i.BrojZuba))
                throw new PoslovnaGreskaException("Neispravan broj zuba");
            if (i.Opis.Length == 0)
                throw new PoslovnaGreskaException("Opis intervencije je obavezan");
            if (i.Datum.Date > DateTime.Today)
                throw new PoslovnaGreskaException("Datum intervencije ne moye biti u buducnosti");

            using var db = new DentalContext();
            if (!db.Pacijenti.Any(p => p.Id == i.PacijentId))
                throw new PoslovnaGreskaException("Izabrani pacijent ne postoji");

            i.Pacijent = null;
            db.Intervencije.Add(i);

            //UC6 <<include>> UC5: intervencija menja status zuba u odontogramu
            OdontogramService.PostaviStatus(db, i.PacijentId, i.BrojZuba, i.StatusPosle);

            db.SaveChanges();//oba upisa idu u jednoj transakciji
        }

        public void Delete(int id)
        {
            using var db = new DentalContext();
            var i = db.Intervencije.Find(id)
                ?? throw new PoslovnaGreskaException("Intervencija vise ne postoji");
            db.Intervencije.Remove(i);
            db.SaveChanges();
        }
    }
}
