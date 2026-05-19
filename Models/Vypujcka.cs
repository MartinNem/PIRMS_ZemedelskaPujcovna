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

        // Kdo si techniku půjčuje
        [Required]
        public int NajemceId { get; set; }

        [ForeignKey("NajemceId")]
        public Uzivatel? Najemce { get; set; }

        // Komu technika patří
        [Required]
        public int PronajimatelId { get; set; }

        [ForeignKey("PronajimatelId")]
        public Uzivatel? Pronajimatel { get; set; }

        [Required]
        public string Stav { get; set; } // "Zadost", "Aktivni", "Dokonceno", "Zamitnuto"

        [Required]
        public DateTime DatumOd { get; set; }

        [Required]
        public DateTime DatumDo { get; set; }
    }
}