

using COMP2139_ICE12.Areas.ProjectManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
namespace COMP2139_ICE12.Data;

public class ApplicationDbContext : IdentityDbContext
{

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        
    }
    
    
    
    public DbSet<Project> Projects { get; set; }
    public DbSet<ProjectTask> ProjectTasks { get; set; }
    public DbSet<ProjectComment> ProjectComments { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Keep the Lab 6 PostgreSQL schema; MVC validates the Lab 7 string lengths.
        modelBuilder.Entity<Project>().Property(p => p.Name).HasColumnType("text");
        modelBuilder.Entity<Project>().Property(p => p.Description).HasColumnType("text");
    }
}