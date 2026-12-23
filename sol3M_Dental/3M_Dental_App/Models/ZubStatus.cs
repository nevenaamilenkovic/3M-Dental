using System;
using System.Collections.Generic;
using System.Text;

namespace _3M_Dental_App.Models
{
    public class ZubStatus:EntitetBase
    {
        public int PacijentId { get; set; }
        public Pacijent? Pacijent { get; set; }
        
        public int BrojZuba { get; set; }
        public StatusZuba Status { get; set; }
    }
}
