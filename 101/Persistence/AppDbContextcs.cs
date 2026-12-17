using _101.Infrastructure.Auth;
using _101.Infrastructure.Caching;
using _101.Infrastructure.DesignPatterns.Repository;
using Microsoft.EntityFrameworkCore;

namespace _101.Persistence
{
    public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users => Set<User>();

        public DbSet<Company> Companies => Set<Company>();

        public DbSet<Product> Products => Set<Product>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Picks up every IEntityTypeConfiguration<T> in this project (Configurations folder).
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }

        //protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        //{
        //    // Store enums as readable text ("Female"), not numbers, in every table.
        //    //configurationBuilder.Properties<Gender>().HaveConversion<string>().HaveMaxLength(20);
        //    //configurationBuilder.Properties<MaritalStatus>().HaveConversion<string>().HaveMaxLength(20);
        //    //configurationBuilder.Properties<IdentityType>().HaveConversion<string>().HaveMaxLength(20);
        //    //configurationBuilder.Properties<GuardianRelationship>().HaveConversion<string>().HaveMaxLength(20);
        //    //configurationBuilder.Properties<EducationLevel>().HaveConversion<string>().HaveMaxLength(20);
        //    //configurationBuilder.Properties<Religion>().HaveConversion<string>().HaveMaxLength(20);
        //}
    }
}
