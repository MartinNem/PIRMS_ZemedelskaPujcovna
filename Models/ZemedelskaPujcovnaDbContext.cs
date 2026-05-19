protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Vypujcka>()
        .HasOne(v => v.Stroj)
        .WithMany(s => s.Vypujcky)
        .HasForeignKey(v => v.StrojId)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<Vypujcka>()
        .HasOne(v => v.Najemce)
        .WithMany()
        .HasForeignKey(v => v.NajemceId)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<Vypujcka>()
        .HasOne(v => v.Pronajimatel)
        .WithMany()
        .HasForeignKey(v => v.PronajimatelId)
        .OnDelete(DeleteBehavior.Restrict);
}