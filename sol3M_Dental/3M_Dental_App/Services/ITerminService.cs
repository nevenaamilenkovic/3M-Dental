using _3M_Dental_App.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace _3M_Dental_App.Services
{
    public interface ITerminService
    {
        List<Termin> GetZaPacijenta(int pacijentId);
        List<Termin> GetZaDan(DateTime dan);
        void Zakazi(Termin t);
        void Otkazi(int id);
    }
}
