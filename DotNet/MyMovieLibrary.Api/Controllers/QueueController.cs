namespace MyMovieLibrary.Api.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyMovieLibrary.Business;
using System;
using System.Threading.Tasks;

/// <summary>
/// Provides endpoints to inspect active, queued, and historical background media tasks,
/// as well as skip or re-queue scheduled tasks.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class QueueController : ControllerBase
{
    private readonly SystemCore systemCore;

    #region [ Constructor ]
    /// <summary>
    /// Initializes a new instance of the <see cref="QueueController"/> class.
    /// </summary>
    /// <param name="systemCore">Business service managing background task queue state and history.</param>
    public QueueController(SystemCore systemCore)
    {
        this.systemCore = systemCore;
    }
    #endregion

    #region [ GetActiveTask ]
    /// <summary>
    /// Returns the currently executing background task, or 204 No Content when the queue is idle.
    /// </summary>
    [HttpGet("active")]
    [Authorize(Roles = "Admin,User")]
    public IActionResult GetActiveTask()
    {
        var activeTask = systemCore.GetActiveTask();
        if (activeTask == null)
            return NoContent(); // 204 No Content when the queue is idle

        return Ok(activeTask);
    }
    #endregion

    #region [ GetFutureTasks ]
    /// <summary>
    /// Retrieves tasks currently scheduled or pending in the background queue.
    /// </summary>
    [HttpGet("future")]
    public IActionResult GetFutureTasks()
    {
        var futureTasks = systemCore.GetFutureTasks();
        return Ok(futureTasks);
    }
    #endregion

    #region [ GetPastTasks ]
    /// <summary>
    /// Retrieves a paginated list of completed or failed background tasks.
    /// </summary>
    [HttpGet("past")]
    public async Task<IActionResult> GetPastTasks([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        // Clamp pagination parameters to safe bounds before querying task history.
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 50;

        var pastTasks = await systemCore.GetPastTasksAsync(page, pageSize);
        return Ok(pastTasks);
    }
    #endregion

    #region [ CancelFutureTask ]
    /// <summary>
    /// Marks a queued future task to be skipped before execution.
    /// </summary>
    [HttpPost("cancel/{taskId}")]
    public IActionResult CancelFutureTask(Guid taskId)
    {
        bool success = systemCore.CancelFutureTask(taskId);
        if (!success)
        {
            return BadRequest(new { Success = false, Message = $"No se pudo cancelar o la tarea {taskId} no está en estado encolado." });
        }

        return Ok(new { Success = true, Message = $"Tarea {taskId} marcada para omitir exitosamente." });
    }
    #endregion

    #region [ ResetFutureTask ]
    /// <summary>
    /// Restores a previously skipped future task back into the active execution queue.
    /// </summary>
    [HttpPost("reset/{taskId}")]
    public IActionResult ResetFutureTask(Guid taskId)
    {
        bool success = systemCore.ResetFutureTask(taskId);
        if (!success)
        {
            return BadRequest(new { Success = false, Message = $"No se pudo restablecer o la tarea {taskId} no está en estado omitido." });
        }

        return Ok(new { Success = true, Message = $"Tarea {taskId} restablecida a la cola exitosamente." });
    }
    #endregion
}