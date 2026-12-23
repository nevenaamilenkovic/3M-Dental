using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace _3M_Dental_App.Models
{
    public class Korisnik:EntitetBase
    {
        [Required, MaxLength(50)]
        public string KorisnickoIme { get; set; } = "";
        [Required]
        public string HesLozinke { get; set; } = "";

        public Uloga Uloga { get; set; }
    }
}
