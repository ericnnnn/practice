using HomelessnessOutreach.Api.Models;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
    public DbSet<ClientEncounter> Encounters => Set<ClientEncounter>();
}