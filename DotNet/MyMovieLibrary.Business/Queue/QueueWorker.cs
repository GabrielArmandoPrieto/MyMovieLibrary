using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MyMovieLibrary.Business.Api.Hubs;
using MyMovieLibrary.Business.Entities.System;
using MyMovieLibrary.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Queue;

/// <summary>
/// Background hosted service that drains priority and standard media task channels,
/// runs periodic maintenance jobs, and broadcasts progress over SignalR.
/// </summary>
public class QueueWorker : BackgroundService
{
    private readonly IQueueManager _queue;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<QueueWorker> _logger;
    private readonly IHubContext<MediaQueueHub>? _hubContext;

    #region [ Constructor ]
    /// <summary>
    /// Initializes a new instance of the <see cref="QueueWorker"/> class.
    /// </summary>
    public QueueWorker(
        IQueueManager queue,
        IServiceProvider serviceProvider,
        ILogger<QueueWorker> logger,
        IHubContext<MediaQueueHub>? hubContext = null)
    {
        _queue = queue;
        _serviceProvider = serviceProvider;
        _logger = logger;
        _hubContext = hubContext;
    }
    #endregion

    #region [ ExecuteAsync ]
    /// <summary>
    /// Runs the main worker loop for daily cleanup, person change sync, and channel task execution.
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(">>> QueueWorker started. Listening to channels (Priority + Standard)...");

        var LastSync = DateTime.Now;
        var UpdateLastSync = () => LastSync = DateTime.Now;
        var IsExpired = () => (DateTime.Now - LastSync).TotalHours >= 2;
        ProcessMediaTaskBaseTables? tables = null;
        DateTime CleanupMediaTaskLastTime = DateTime.MinValue;
        DateTime DeceasedSyncLastTime = DateTime.MinValue;
        DateOnly? lastDeceasedSyncDate = null;

        while (!stoppingToken.IsCancellationRequested)
        {
            #region [ CleanupMediaTask... ]
            // Run once per day to purge completed task records older than 7 days.
            if (DateTime.Now.Date > CleanupMediaTaskLastTime)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var context = scope.ServiceProvider.GetRequiredService<SystemContext>();
                        int borrados = await context.Database.ExecuteSqlRawAsync(
                            "DELETE FROM MediaTasks WHERE FinishedOn < DATEADD(day, -7, GETUTCDATE())",
                            stoppingToken);

                        _logger.LogInformation($"Maintenance: Removed {borrados} old records.");
                        CleanupMediaTaskLastTime = DateTime.Now.Date;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Automatic cleanup failed: {ex.Message}");
                }
            }
            #endregion

            #region [ Deceased Check ]
            // Run daily within the early-morning window to sync recent person updates from TMDB.
            if (DateTime.Now.Date > DeceasedSyncLastTime && DateTime.Now.Hour >= 1 && DateTime.Now.Hour <= 5)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var business = scope.ServiceProvider.GetRequiredService<BusinessCore>();
                        var today = DateOnly.FromDateTime(DateTime.Now);

                        DateOnly startDate;
                        DateOnly endDate = today;

                        if (lastDeceasedSyncDate == null)
                        {
                            startDate = today.AddDays(-4);
                        }
                        else
                        {
                            int daysDiff = (today.ToDateTime(TimeOnly.MinValue) - lastDeceasedSyncDate.Value.ToDateTime(TimeOnly.MinValue)).Days;
                            int daysToSync = Math.Min(daysDiff, 5);
                            startDate = daysToSync > 0 ? today.AddDays(-daysToSync) : today;
                        }

                        _logger.LogInformation($"Syncing deceased people from TMDB: {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}...");
                        await business.CheckPersonChanges(startDate, endDate, stoppingToken);

                        lastDeceasedSyncDate = today;
                        DeceasedSyncLastTime = DateTime.Now.Date;

                        _logger.LogInformation("Deceased people sync completed successfully.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Automatic deceased sync failed: {ex.Message}");
                }
            }
            #endregion

            ProcessingTaskMedia? task = null;

            // Always drain priority tasks first before consuming from the standard channel.
            if (!_queue.PriorityReader.TryRead(out task))
            {
                if (!_queue.StandardReader.TryRead(out task))
                {
                    _logger.LogDebug("Waiting new tasks...");

                    await Task.WhenAny(
                        _queue.PriorityReader.WaitToReadAsync(stoppingToken).AsTask(),
                        _queue.StandardReader.WaitToReadAsync(stoppingToken).AsTask(),
                        Task.Delay(TimeSpan.FromMinutes(1), stoppingToken)
                    );

                    if (!_queue.PriorityReader.TryRead(out task))
                    {
                        _queue.StandardReader.TryRead(out task);
                    }
                }
            }

            if (task == null || task.Status != ProcessingTaskStatus.Queued)
            {
                if (task != null) _queue.RemoveFromTracker(task.Id);
                continue;
            }

            try
            {
                task.Status = ProcessingTaskStatus.FetchingData;

                // Notify connected clients as soon as task execution begins.
                if (_hubContext != null)
                {
                    await _hubContext.Clients.All.SendAsync("TaskProgressUpdated", task, cancellationToken: stoppingToken);
                }

                if (task.customHandler == null)
                {
                    _logger.LogInformation($"Starting {(task.Status == ProcessingTaskStatus.Queued ? "Priority" : "Standard")} - {task.MediaType}: {task.MediaId}-{(task.Title == null ? "Unknown Media" : task.Title[Languages.en])}");
                }

                using (var scope = _serviceProvider.CreateScope())
                {
                    var business = scope.ServiceProvider.GetRequiredService<BusinessCore>();

                    // Refresh cached base lookup tables every two hours or on initial run.
                    if (tables == null || IsExpired()) tables = await business.CheckBaseTables(stoppingToken);
                    UpdateLastSync();

                    if (task.customHandler != null)
                    {
                        await task.customHandler(task, stoppingToken);
                    }
                    else
                    {
                        await business.ProcessMediaTask(task, tables, stoppingToken);
                    }

                    task.Step = ProcessingTaskMediaStep.Done;
                    task.Progress = 1;
                }

                task.Status = ProcessingTaskStatus.Success;
                _logger.LogInformation("Done!");
            }
            catch (Exception ex)
            {
                task.Status = ProcessingTaskStatus.Failed;
                task.Error = ex.Message;
                _logger.LogError($"Error processing {task.Title}: {ex.Message}");
            }
            finally
            {
                #region [ Record Media Task... ]
                // Persist standard media tasks to history; custom handlers manage their own lifecycle.
                if (task.customHandler == null)
                {
                    task.FinishedOn = DateTime.UtcNow;
                    MediaTask MyMediaTask = new()
                    {
                        MediaTaskStatus = (byte)task.Status,
                        MediaType = (byte)task.MediaType,
                        EntityId = task.EntityId,
                        Title = task.Title.ToXml(),
                        MediaPosterUrl = task.MediaPosterUrl,
                        PostedOn = task.PostedOn,
                        FinishedOn = task.FinishedOn,
                        Error = task.Error
                    };

                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var context = scope.ServiceProvider.GetRequiredService<SystemContext>();
                        context.Add(MyMediaTask);
                        await context.SaveChangesAsync(stoppingToken);
                    }
                }
                #endregion

                if (_hubContext != null)
                {
                    await _hubContext.Clients.All.SendAsync("TaskFinished", task.Id, cancellationToken: stoppingToken);
                    await _hubContext.Clients.All.SendAsync("TaskProgressUpdated", null, cancellationToken: stoppingToken);
                }

                _queue.RemoveFromTracker(task.Id);
            }
        }
    }
    #endregion
}