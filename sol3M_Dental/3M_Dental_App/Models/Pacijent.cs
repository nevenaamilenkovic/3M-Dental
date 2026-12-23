using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace _3M_Dental_App.Models
{
    public class Pacijent:EntitetBase
    {
        [Required,MaxLength(50)]
        public string Ime { get; set; } = "";

        [Required, MaxLength(50)]
        public string Prezime { get; set; } = "";
        public DateTime DatumRodjenja { get; set; }


        //za jednog pacijenta moze da se zakaze vise termina
        public List<Termin> Termini { get; set; } = new();
        //jedan pacijent moze imati vise intervencijaa
        public List<Intervencija> Intervencije { get; set; } = new();
        //jedan pacijent ima vise zuba i svaki zub moze imati razlicite statuse
        public List<ZubStatus> ZubStatusi { get; set; } = new();

        public string PunoIme => $"{Ime} {Prezime}";

        [Phone, MaxLength(30)]
        public string? Telefon { get; set; }
    }
}
