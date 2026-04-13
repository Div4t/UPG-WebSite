using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace UPG.Data
{
    // Permite generar migraciones sin necesitar la base de datos activa
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseMySql(
                "Server=localhost;Database=upg_db;User=root;Password=Repoio.123;",
                ServerVersion.Parse("8.0.0-mysql")
            );
            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
