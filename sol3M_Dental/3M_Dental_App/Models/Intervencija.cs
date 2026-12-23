using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace _3M_Dental_App.Models
{
    public class Intervencija:EntitetBase
    {
        public int PacijentId { get; set; }
        public Pacijent? Pacijent { get; set; }


        public DateTime Datum { get; set; }

        //ovde se misli na stomatoloske oznake stalnih zuba
        //mozda promenim u buducnosti
        //razlikuju se od ordinacije do ordinacije, svako koristi drugaciji sistem oznake
        [Range(11, 48)]
        public int BrojZuba { get; set; }

        [Required, MaxLength(500)]
        public string Opis { get; set; } = "";



        public StatusZuba StatusPosle { get; set; }
    }
}
