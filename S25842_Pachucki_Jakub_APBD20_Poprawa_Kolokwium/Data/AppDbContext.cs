using Microsoft.EntityFrameworkCore;

namespace S25842_Pachucki_Jakub_APBD20_Poprawa_Kolokwium.Data;

public class AppDbContext : DbContext
{
    protected AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
    }

}