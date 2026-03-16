using Microsoft.EntityFrameworkCore;
namespace WaterProject.API.Data
{
    public class WaterDbContext : DbContext
    {
        public WaterDbContext(DbContextOptions<WaterDbContext> options) : base(options) //builds instance of db for us to use
        {

        }
        public DbSet<Project> Projects { get; set; } // This will create a table named "Projects" in the database
    }
}
