using _3M_Dental_App.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace _3M_Dental_App.Services
{
    public interface IKorisnikService
    {
        Korisnik? Prijavi(string korisnickoIme, string lozinka);
        void Dodaj(string korisnickoIme, string lozinka, Uloga uloga);
        void NapraviPodrazumevanogAdminaAkoNema();
    }
}
