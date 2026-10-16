namespace COMP2139_ICE12.Models;

public class ProjectTask
{
    public int ProjectTaskId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    
    //Relationship
    public int ProjectId { get; set; }
    public Project? Project { get; set; }
    
    
}