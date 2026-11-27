using System.ComponentModel.DataAnnotations;

namespace COMP2139_ICE12.Areas.ProjectManagement.Models;

public class ProjectTask
{
    public int ProjectTaskId { get; set; }
    [Display(Name = "Task Title")]
    public string Title { get; set; }
    public string Description { get; set; }
    
    //Relationship
    public int ProjectId { get; set; }
    public Project? Project { get; set; }
    
    
}