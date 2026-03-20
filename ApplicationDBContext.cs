using Microsoft.EntityFrameworkCore;
using MVCPractice.Models;

namespace MVCPractice
{
    public class ApplicationDBContext :DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        { }

        public DbSet<Student> students { get; set; }    
    }
}
