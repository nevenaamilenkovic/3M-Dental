using _3M_Dental_App.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace _3M_Dental_App.Services
{
    public interface IIntervencijaService
    {
        List<Intervencija> GetZaPacijenta(int pacijentId);
        void Add(Intervencija i);
        void Delete(int id);
    }
}