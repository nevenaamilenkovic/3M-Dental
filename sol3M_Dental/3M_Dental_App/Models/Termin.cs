using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace _3M_Dental_App.Models
{
    public class Termin:EntitetBase
    {
        //public const int PodrazumevanoTrajanjeMin = 30;

        public int PacijentId { get; set; }
        public Pacijent? Pacijent { get; set; }

        public DateTime Pocetak { get; set; }
        
        [Range(5,480)]
        public int TrajanjeMin { get; set; } = 30;
        //public int? TrajanjeMin { get; set; } = 30;
        [MaxLength(500)]
        public string? Napomena { get; set; }

        public DateTime Kraj()
        {
           //return Pocetak.AddMinutes(TrajanjeMin ?? PodrazumevanoTrajanjeMin);
           return Pocetak.AddMinutes(TrajanjeMin);
        }
    }
}
