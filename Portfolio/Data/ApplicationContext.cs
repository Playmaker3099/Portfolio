using Microsoft.EntityFrameworkCore;
using Portfolio.Models;

namespace Portfolio.Data
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options)
            : base(options)
        {
        }

        public DbSet<Project> Projects { get; set; }
        public DbSet<Certification> Certificates { get; set; }
        public DbSet<Achievement> Achievements { get; set; }
        public DbSet<Blog> Blogs { get; set; }
    }
}