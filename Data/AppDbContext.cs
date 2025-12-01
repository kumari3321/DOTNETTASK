using DotNetTask.Models;
using Microsoft.EntityFrameworkCore;

namespace DotNetTask.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
           : base(options)
        {
        }

        public DbSet<Patient> Patients { get; set; }
    }
}
