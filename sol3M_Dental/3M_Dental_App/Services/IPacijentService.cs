using _3M_Dental_App.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace _3M_Dental_App.Services
{
    public interface IPacijentService
    {
        List<Pacijent> GetAll();
        Pacijent? GetById(int id);
        void Add(Pacijent p);
        void Update(Pacijent p);
        void Delete(int id);
    }
}
