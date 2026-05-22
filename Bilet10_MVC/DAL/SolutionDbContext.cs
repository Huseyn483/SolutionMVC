using Bilet10_MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace Bilet10_MVC.DAL
{
    public class SolutionDbContext : DbContext
    {
        public SolutionDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Solution> solutions { get; set; }
    }
}
