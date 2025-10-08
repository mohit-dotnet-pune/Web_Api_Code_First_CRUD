using Microsoft.EntityFrameworkCore;
using Web_Api_Code_First_CRUD.Model;

namespace Web_Api_Code_First_CRUD.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) { 
        
        }

        public DbSet<Bike> Bikes { get; set; }
    }
}
