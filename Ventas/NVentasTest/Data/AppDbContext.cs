using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<VentaDetalle> Detalles => Set<VentaDetalle>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Venta>()
            .HasMany(v => v.Detalles)
            .WithOne(d => d.Venta)
            .HasForeignKey(d => d.VentaId);
    }
}