using Microsoft.EntityFrameworkCore;
using SpecialistsApi.Models;

namespace SpecialistsApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Specialist> Specialists => Set<Specialist>();
}
