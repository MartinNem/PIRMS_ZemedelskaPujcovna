using System.ComponentModel.DataAnnotations;

namespace ZemedelskaPujcovna.Models
{
    public class Stroj
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nazev { get; set; }

        [Required]
        public string Typ { get; set; } // např. Traktor, Kombajn, Pluh

        [Required]
        [Range(0, int.MaxValue)]
        public int DostupneKusy { get; set; }

        [Required]
        public string StavTechniky { get; set; }

        public ICollection<Vypujcka> Vypujcky { get; set; } = new List<Vypujcka>();
    }
}