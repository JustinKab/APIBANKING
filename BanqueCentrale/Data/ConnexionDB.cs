using Microsoft.EntityFrameworkCore;
namespace BanqueCentrale.Data
{
    public class ConnexionDB : DbContext
    {
        public ConnexionDB(DbContextOptions<ConnexionDB> options) : base(options)
        {

        }

        public DbSet<Client> clients { get; set; } = null!;
        public DbSet<Compte> comptes { get; set; } = null!;
        public DbSet<Nature> natures { get; set; } = null!;
        public DbSet<Operation> operations { get; set; } = null!;
        public DbSet<Mouvement> mouvements { get; set; } = null!;
    }
}
