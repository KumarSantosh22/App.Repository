using Microsoft.EntityFrameworkCore;

namespace App.Repository.Repositories
{
    public class AppDbContext: DbContext
    {
        protected AppDbContext(
        DbContextOptions options)
        : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                GetType().Assembly);
        }
    }
}
