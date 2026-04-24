using CurdAuthApiProject.Models;
using Microsoft.EntityFrameworkCore;

namespace CurdAuthApiProject.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> tblUsers { get; set; }
    }
}
