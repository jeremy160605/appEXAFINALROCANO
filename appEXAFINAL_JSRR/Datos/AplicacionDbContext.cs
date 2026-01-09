using appEXAFINAL_JSRR.Models;
using Microsoft.EntityFrameworkCore;

namespace appEXAFINAL_JSRR.Datos
{
    public class AplicacionDbContext : DbContext
    {
        public AplicacionDbContext(DbContextOptions<AplicacionDbContext> options) : base(options) { }

        public DbSet<Entrenador> Entrenadores { get; set; }
    }
}
