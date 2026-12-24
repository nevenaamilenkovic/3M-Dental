using _3M_Dental_App.Data;
using _3M_Dental_App.Helpers;
using _3M_Dental_App.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;


namespace _3M_Dental_App.Services
{
    public class OdontogramService:IOdontogramService
    {
        public Dictionary<int, StatusZuba> GetStatusi(int pacijentId)
        {
            using var db = new DentalContext();
            return db.ZubStatusi.AsNoTracking()
                .Where(z => z.PacijentId == pacijentId)
                .ToDictionary(z => z.BrojZuba, z => z.Status);
        }

        //jedna transakcija
        internal static void PostaviStatus(DentalContext db, int pacijentId, int brojZuba, StatusZuba status)
        {
            if (!FdiHelper.JeIspravanBroj(brojZuba))
                throw new PoslovnaGreskaException("Neispravan broj zuba");

            var postojeci = db.ZubStatusi
                .FirstOrDefault(z => z.PacijentId == pacijentId && z.BrojZuba == brojZuba);

            if (status == StatusZuba.Zdrav)
            {
                if (postojeci != null) db.ZubStatusi.Remove(postojeci);
            }
            else if (postojeci == null)
            {
                db.ZubStatusi.Add(new ZubStatus { PacijentId = pacijentId, BrojZuba = brojZuba, Status = status });
            }
            else
            {
                postojeci.Status = status;
            }
        }

        public void SetStatus(int pacijentId, int brojZuba, StatusZuba status)
        {
            using var db = new DentalContext();
            PostaviStatus(db, pacijentId, brojZuba, status);
            db.SaveChanges();
        }
    }
}
