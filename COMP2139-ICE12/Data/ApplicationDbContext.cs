

using COMP2139_ICE12.Areas.ProjectManagement.Models;
using Microsoft.EntityFrameworkCore;
namespace COMP2139_ICE12.Data;

public class ApplicationDbContext : DbContext
{

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
        
    }
    
    
    
    public DbSet<Project> Projects { get; set; }
    public DbSet<ProjectTask> ProjectTasks { get; set; }
    // Add DbSet for other entities like Tasks in the future
}