using COMP2139_ICE12.Areas.ProjectManagement.Models;
using COMP2139_ICE12.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace COMP2139_ICE12.Areas.ProjectManagement.Controllers;

// Controller responsible for managing Project CRUD operations in the COMP2139 ICE application.
[Area("ProjectManagement")]
[Route("[area]/[controller]/[action]")]
public class ProjectController : Controller
{
    private readonly ApplicationDbContext _context;

    // Initializes a new instance of the ProjectController class with the given database context.
    public ProjectController(ApplicationDbContext context)
    {
        // Assign the injected database context to the private field
        _context = context;
    }
    
    // GET: Project/Index - Retrieves and displays all projects.
    [HttpGet]
    public IActionResult Index() 
    {         
        // Retrieve all project records from the database (Lab#3)
        var projects = _context.Projects.ToList();
        
        // Pass the list of projects to the Index view for rendering
        return View(projects); 
    } 

    // GET: Project/Create - Renders the create project view form.
    [HttpGet]
    public IActionResult Create()
    {
        // Return the empty creation form view to the client
        return View();
    }
    
    // POST: Project/Create - Processes new project submission and saves it to the database.
   
    [HttpPost] 
    [ValidateAntiForgeryToken] 
    public IActionResult Create(Project project) 
    { 
        if (ModelState.IsValid) 
        { 
            // Convert to UTC before saving 
            project.StartDate = ToUtc(project.StartDate); 
            project.EndDate = ToUtc(project.EndDate); 
            _context.Projects.Add(project); 
            _context.SaveChanges(); 
            return RedirectToAction("Index"); 
        } 
        return View(project); 
    } 
    private DateTime ToUtc(DateTime input) 
    { 
        if (input.Kind == DateTimeKind.Utc) 
            return input; 
        if (input.Kind == DateTimeKind.Unspecified) 
            return DateTime.SpecifyKind(input, DateTimeKind.Utc); // assume local is already UTC 
        return input.ToUniversalTime(); 
    } 
    // GET: Project/Details/{id} - Displays details for a specific project.
    [HttpGet]
    public IActionResult Details(int id) 
    {   
        // Query the database for the first project matching the specified ID
        var project = _context.Projects.FirstOrDefault(p => p.ProjectId == id);
        
        // Return a 404 Not Found result if the project does not exist
        if (project == null)
        {
            return NotFound();
        }
        
        // Pass the found project model to the Details view
        return View(project); 
    }

    // GET: Project/Edit/{id} - Renders the edit view for an existing project.
    [HttpGet]
    public IActionResult Edit(int id)
    {
        // Look up the project by its primary key in the database
        var project = _context.Projects.Find(id);
        
        // Return 404 Not Found if the project does not exist
        if (project == null)
        {
            return NotFound();
        }
        
        // Pass the project model to the Edit view for modification
        return View(project);
    }
    
    // Lab4 - Part3 - #2 
    // POST: Project/Edit/{id} - Updates an existing project in the database.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, [Bind("ProjectId","Name","Description")] Project project) 
    { 
        // Verify that the route ID matches the submitted project ID
        if (id != project.ProjectId) 
        { 
            return NotFound(); 
        } 

        // Check if the submitted form data is valid
        //--Missing code
        if (ModelState.IsValid)
        {
            project.StartDate = ToUtc(project.StartDate);
            project.EndDate = ToUtc(project.EndDate);
        
            try 
            { 
                // Mark the project entity as modified and save updates to the database
                _context.Projects.Update(project); 
                _context.SaveChanges(); 
            } 
            catch (DbUpdateConcurrencyException) 
            { 
                // Handle concurrency conflicts by checking if the project still exists
                if (!ProjectExists(project.ProjectId)) 
                { 
                    return NotFound(); 
                } 
                else 
                { 
                    throw; 
                } 
            } 
            // Redirect to Index upon successful update
            return RedirectToAction("Index"); 
        } 
        
        // Return view with model if validation fails
        return View(project); 
    } 

    // Helper method to check if a project exists in the database by its ID.
    private bool ProjectExists(int id) 
    { 
        // Check if any project record matches the given ID
        return _context.Projects.Any(e => e.ProjectId == id); 
    }
    
    // Lab 6 - Project Search Functionality
// Custom route for search functionality
// Accessible at /Projects/Search/{searchString?}

    [HttpGet("Search/{searchString?}")]
    public async Task<IActionResult> Search(string searchString)
    {
        var projectsQuery = _context.Projects.AsQueryable();
        bool searchPerformed = !string.IsNullOrWhiteSpace(searchString);

        if (searchPerformed)
        {
            searchString = searchString.ToLower(); 
            projectsQuery = projectsQuery.Where(p => p.Name.ToLower().Contains(searchString) || (p.Description != null && p.Description.ToLower().Contains(searchString)));
        }
        var projects = await projectsQuery.ToListAsync();
        ViewData["SearchPerformed"] = searchPerformed;
        ViewData["SearchString"] = searchString;
        return View("Index", projects);
    }
    

    // GET: Project/Delete/{id} - Renders the delete confirmation view for a specific project.
    [HttpGet]
    public IActionResult Delete(int id)
    {
        // Retrieve the project to be deleted by ID
        var project = _context.Projects.FirstOrDefault(p => p.ProjectId == id);
        
        // Return 404 Not Found if the project does not exist
        if (project == null)
        {
            return NotFound();
        }
        
        // Pass the project model to the delete confirmation view
        return View(project);
    }
    
    // POST: Project/DeleteConfirmed/{id} - Confirms and executes the deletion of a project.
    [HttpPost, ActionName("DeleteConfirmed")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        // Find the project record in the database by ID
        var project = _context.Projects.Find(id);
        
        // If found, remove it from the context and save database changes
        if (project != null)
        {   
            //Remove the project entity from the database context then save changes to the database
          _context.Projects.Remove(project);
            _context.SaveChanges();
            // Redirect back to the Index action after successful deletion
            return RedirectToAction("Index");
        }
        // Return view if project was not found
        return NotFound();
    }
}
