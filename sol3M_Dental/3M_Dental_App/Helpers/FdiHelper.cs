using System;
using System.Collections.Generic;
using System.Text;

namespace _3M_Dental_App.Helpers
{
    public static class FdiHelper
    {
        //is[ravni brojevi zuba 11-18, 21-28, 31-38, 41-48
        public static bool JeIspravanBroj(int broj)
        {
            int kvadrant = broj / 10;
            int zub = broj % 10;
            return kvadrant >= 1 && kvadrant <= 4 && zub >= 1 && zub <= 8;
        }
    }
}
