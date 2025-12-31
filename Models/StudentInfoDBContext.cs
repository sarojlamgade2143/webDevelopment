using Microsoft.EntityFrameworkCore;

namespace webDevelopment.Models
{
    public class StudentInfoDBContext:DbContext
    {
        public StudentInfoDBContext(DbContextOptions option):base(option) 
        { }
        public DbSet<Student> Students { get; set; }

    }
}