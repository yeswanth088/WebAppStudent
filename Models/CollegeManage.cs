using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design.Internal;

namespace WebExer.Models
{
    public class CollegeManage:DbContext
    {
        public CollegeManage(DbContextOptions<CollegeManage> op):base(op)
        {

        }

        public DbSet<Admin> admins_tab { get; set; }
        public DbSet<Parent> parents_tab { get; set; }
        public DbSet<Student> students_tab { get; set; }
        public DbSet<Stream> streams_tab { get; set; }
        public DbSet<Professor> professors_tab { get; set; }

    }
}
