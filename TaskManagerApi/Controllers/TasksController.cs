using Microsoft.AspNetCore.Mvc;
using TaskManagerApi.Models;

namespace TaskManagerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private static readonly List<TaskItem> Tasks = new();
    private static int _nextId = 1;

    [HttpGet]
    public ActionResult<List<TaskItem>> GetAll() => Tasks;

    [HttpGet("{id}")]
    public ActionResult<TaskItem> GetById(int id)
    {
        var task = Tasks.FirstOrDefault(t => t.Id == id);
        return task is null ? NotFound() : task;
    }

    [HttpPost]
    public ActionResult<TaskItem> Create(TaskItem task)
    {
        task.Id = _nextId++;
        Tasks.Add(task);
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }
    [HttpPut("{id}")]
    public IActionResult Update(int id, TaskItem updated)
    {
        var task = Tasks.FirstOrDefault(t => t.Id == id);
        if (task is null) return NotFound();
        task.Title = updated.Title;
        task.IsDone = updated.IsDone;
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var task = Tasks.FirstOrDefault(t => t.Id == id);
        if (task is null) return NotFound();
        Tasks.Remove(task);
        return NoContent();
    }
}