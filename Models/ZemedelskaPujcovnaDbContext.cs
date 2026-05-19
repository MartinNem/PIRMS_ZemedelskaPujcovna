using Microsoft.EntityFrameworkCore;

namespace ZemedelskaPujcovna.Models
{
    public class ZemedelskaPujcovnaDbContext : DbContext
    {
        public ZemedelskaPujcovnaDbContext(DbContextOptions<ZemedelskaPujcovnaDbContext> options)
            : base(options)
        {
        }

        public DbSet<Uzivatel> Uzivatele { get; set; }
        public DbSet<Stroj> Stroje { get; set; }
        public DbSet<Vypujcka> Vypujcky { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Vypujcka>()
                .HasOne(v => v.Stroj)
                .WithMany(s => s.Vypujcky)
                .HasForeignKey(v => v.StrojId);

            modelBuilder.Entity<Vypujcka>()
                .HasOne(v => v.Uzivatel)
                .WithMany(u => u.Vypujcky)
                .HasForeignKey(v => v.UzivatelId);
        }
    }
}