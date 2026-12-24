using _3M_Dental_App.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace _3M_Dental_App.Services
{
    public interface IOdontogramService
    {
        Dictionary<int, StatusZuba> GetStatusi(int pacijentId);
        void SetStatus(int pacijentId, int brojZuba, StatusZuba status);
    }
}
