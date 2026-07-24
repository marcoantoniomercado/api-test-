using Microsoft.EntityFrameworkCore;
using ProductosApi.Models;

namespace ProductosApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Producto> Productos => Set<Producto>();
}
