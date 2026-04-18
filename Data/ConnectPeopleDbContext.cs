using ConnectPeople.Data.Configurations;
using ConnectPeople.Entity;
using Microsoft.EntityFrameworkCore;

namespace ConnectPeople.Data
{
    public class ConnectPeopleDbContext : DbContext
    {
        public ConnectPeopleDbContext(DbContextOptions<ConnectPeopleDbContext> options) : base(options)
        {
        }

        public DbSet<User> users {get; set;}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            base.OnModelCreating(modelBuilder);
        }
    }
}