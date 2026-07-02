using Microsoft.AspNetCore.Mvc;
using Server.Models;

namespace Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private static List<TaskItem> _tasks = new();

    [HttpGet]
    public ActionResult<List<TaskItem>> GetAll()
    {
        return Ok(_tasks);
    }

    [HttpGet("{id}")]
    public ActionResult<TaskItem> GetById(string id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null) return NotFound();
        return Ok(task);
    }

    [HttpPost]
    public ActionResult<TaskItem> Create([FromBody] TaskItem task)
    {
        task.Id = Guid.NewGuid().ToString();
        task.CreatedAt = DateTime.UtcNow;
        _tasks.Add(task);
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    [HttpPut("{id}")]
    public ActionResult<TaskItem> Update(string id, [FromBody] TaskItem updatedTask)
    {
        var index = _tasks.FindIndex(t => t.Id == id);
        if (index == -1) return NotFound();
        updatedTask.Id = id;
        _tasks[index] = updatedTask;
        return Ok(updatedTask);
    }

    [HttpDelete("{id}")]
    public ActionResult Delete(string id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null) return NotFound();
        _tasks.Remove(task);
        return NoContent();
    }
}
