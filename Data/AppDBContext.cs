using BlazorAppServerSide.Models;
using Microsoft.EntityFrameworkCore;
namespace BlazorAppServerSide.Data
{
    public class AppDBContext: DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {

        }
        public DbSet<Person> People { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Location> Locations { get; set; }
        protected AppDBContext()
        {
        }
    }
}
