using CV_Projekt.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace CV_Projekt.Data
{
    public class CVProjectDbContext : IdentityDbContext<ApplicationUser>
    {
        public CVProjectDbContext(DbContextOptions<CVProjectDbContext> options)
            : base(options) { }


        //DbSet<ApplicationUser> behövs inte då använder IdentityDbContext (?)
        public DbSet<CV> Cvs { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Message> Messages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

    }
}
