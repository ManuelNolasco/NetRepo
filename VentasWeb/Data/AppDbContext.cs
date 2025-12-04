using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // DbSet para la tabla Users
    public DbSet<Usuario> Usuarios { get; set; }
}
