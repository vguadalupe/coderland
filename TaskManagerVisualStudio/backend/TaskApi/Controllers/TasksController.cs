using Microsoft.AspNetCore.Mvc;
using TaskApi.Models;
using TaskApi.Services;

namespace TaskApi.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_taskService.GetAll());
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateTaskRequest request)
    {
        try
        {
            var task = _taskService.Create(request);
            return Created($"/api/tasks/{task.Id}", task);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:int}/complete")]
    public IActionResult Complete(int id)
    {
        var updated = _taskService.Complete(id);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var deleted = _taskService.Delete(id);
        return deleted ? NoContent() : NotFound();
    }
}
