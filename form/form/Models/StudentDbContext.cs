using Application_web.Models;
using Microsoft.EntityFrameworkCore;

namespace form.Models
{
    public class StudentDbContext: DbContext
    {  
        public StudentDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Student> students { get; set; }

    }
}
