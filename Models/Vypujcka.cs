using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZemedelskaPujcovna.Models
{
    public class Vypujcka
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int StrojId { get; set; }
        
        [ForeignKey("StrojId")]
        public Stroj? Stroj { get; set; }

        [Required]
        public int UzivatelId { get; set; }

        [ForeignKey("UzivatelId")]
        public Uzivatel? Uzivatel { get; set; }

        [Required]
        public string Stav { get; set; } // "Zadost", "Aktivni", "Dokonceno", "Zamitnuto"

        [Required]
        public DateTime DatumOd { get; set; }

        [Required]
        public DateTime DatumDo { get; set; }
    }
}