using System;
using System.Collections.Generic;
using System.Text;

namespace _3M_Dental_App.Services
{
    //greska koju samo korisnik treba da vidi, viewModel samo ovaj tip hvata i prikazuje
    public class PoslovnaGreskaException:Exception
    {
        public PoslovnaGreskaException(string poruka) : base(poruka) { }
    }
}
