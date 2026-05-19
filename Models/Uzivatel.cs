using System.ComponentModel.DataAnnotations;

namespace ZemedelskaPujcovna.Models
{
    public class Uzivatel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Jmeno { get; set; }

        [Required]
        [StringLength(50)]
        public string Prijmeni { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Heslo { get; set; }

        [Required]
        public string Role { get; set; } // "Zakaznik" nebo "Zamestnanec"

        public ICollection<Vypujcka> Vypujcky { get; set; } = new List<Vypujcka>();
    }
}