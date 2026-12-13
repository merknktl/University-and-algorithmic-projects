using System.Data.Entity;

namespace OgrenciOdevSistemi.Models
{
    public class SchoolContext : DbContext
    {
        public SchoolContext() : base("name=SchoolConnection")
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Assignment> Assignments { get; set; }
    }
}
