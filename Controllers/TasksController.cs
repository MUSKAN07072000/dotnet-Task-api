using Microsoft.AspNetCore.Mvc;
using TaskApi.Models;
using System.Text.Json; // for using the PATCH method
namespace TaskApi.Controllers;



[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    // we call external api using the httpclient
    private readonly HttpClient _httpClient;

    private static List<TaskItem> _tasks = new()
    {
        new TaskItem { Id = 1, Title = "Learn .NET", IsCompleted = false },
        new TaskItem { Id = 2, Title = "Build API", IsCompleted = true }
    };


    //for calling external API
    public TasksController(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    [HttpGet]
    public IActionResult GetTasks()
    {
        return Ok(_tasks);
    }

    [HttpPost]
    public IActionResult CreateTask([FromBody] TaskItem task)
    {
        task.Id = _tasks.Count + 1;
        _tasks.Add(task);

        return CreatedAtAction(nameof(GetTasks), task);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateTask(int id, [FromBody] TaskItem updatedTask)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null) return NotFound();

        task.Title = updatedTask.Title;
        task.IsCompleted = updatedTask.IsCompleted;

        return NoContent(); // 204 ? standard for successful update
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteTask(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null) return NotFound();

        _tasks.Remove(task);
        return NoContent();
    }
    [HttpPatch("{id}")]
    public IActionResult PatchTask(int id, [FromBody] Dictionary<string, JsonElement> updates)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task == null) return NotFound();

        if (updates.ContainsKey("Title"))
            task.Title = updates["Title"].GetString(); // JsonElement ? string

        if (updates.ContainsKey("IsCompleted"))
            task.IsCompleted = updates["IsCompleted"].GetBoolean(); // JsonElement ? bool

        return NoContent();
    }
    // calling external api but just returning the data as it is
    [HttpGet("external")]
    public async Task<IActionResult> CallAnotherApi()
    {
        var response = await _httpClient.GetAsync(
            "https://jsonplaceholder.typicode.com/todos/1"
        );

        var data = await response.Content.ReadAsStringAsync();

        return Ok(data);
    }

    // calling external api but deserializing the data nd combining it with existing data
    [HttpGet("with-external")]
    public async Task<IActionResult> GetTasksWithExternal()
    {
        var response = await _httpClient.GetAsync(
            "https://jsonplaceholder.typicode.com/todos/1"
        );

        var externalTask = JsonSerializer.Deserialize<object>(
            await response.Content.ReadAsStringAsync()
        );

        return Ok(new
        {
            LocalTasks = _tasks,
            ExternalTask = externalTask
        });
    }
}

