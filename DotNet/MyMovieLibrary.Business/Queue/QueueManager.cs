using MyMovieLibrary.Common;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Queue;

/// <summary>
/// Coordinates priority and standard background task channels along with live status tracking.
/// </summary>
public interface IQueueManager
{
    // Separate channel readers allow workers to prioritize high-priority tasks over standard ones.
    ChannelReader<ProcessingTaskMedia> PriorityReader { get; }
    ChannelReader<ProcessingTaskMedia> StandardReader { get; }

    ValueTask WriteTaskAsync(ProcessingTaskMedia task, bool isPriority = false);
    void RemoveFromTracker(Guid taskId);
    ConcurrentDictionary<Guid, ProcessingTaskMedia> GetTracker();
    ProcessingTaskMedia? GetTaskStatus(Guid taskId);
    bool ToggleSkip(Guid taskId);
}

/// <summary>
/// Thread-safe in-memory queue manager backed by unbounded channels and concurrent dictionaries.
/// </summary>
public class QueueManager : IQueueManager
{
    private readonly Channel<ProcessingTaskMedia> _priorityQueue;
    private readonly Channel<ProcessingTaskMedia> _standardQueue;
    private readonly ConcurrentDictionary<Guid, ProcessingTaskMedia> _statusTracker;
    private readonly ConcurrentDictionary<Guid, ProcessingTaskMedia> _tracker = new();

    /// <summary>
    /// Initializes unbounded priority and standard task channels and the status tracker.
    /// </summary>
    public QueueManager()
    {
        _priorityQueue = Channel.CreateUnbounded<ProcessingTaskMedia>();
        _standardQueue = Channel.CreateUnbounded<ProcessingTaskMedia>();
        _statusTracker = new ConcurrentDictionary<Guid, ProcessingTaskMedia>();
    }

    /// <summary>
    /// Registers a task in the live status tracker and writes it to the priority or standard channel.
    /// </summary>
    public async ValueTask WriteTaskAsync(ProcessingTaskMedia task, bool isPriority = false)
    {
        // Register the task before enqueueing so status lookups can observe it immediately.
        _statusTracker.TryAdd(task.Id, task);

        if (isPriority)
        {
            await _priorityQueue.Writer.WriteAsync(task);
        }
        else
        {
            await _standardQueue.Writer.WriteAsync(task);
        }
    }

    public ChannelReader<ProcessingTaskMedia> PriorityReader => _priorityQueue.Reader;
    public ChannelReader<ProcessingTaskMedia> StandardReader => _standardQueue.Reader;

    /// <summary>
    /// Retrieves the tracked state of a task by identifier, if still present.
    /// </summary>
    public ProcessingTaskMedia? GetTaskStatus(Guid taskId) =>
        _statusTracker.TryGetValue(taskId, out var task) ? task : null;

    /// <summary>
    /// Returns a snapshot of all currently tracked tasks.
    /// </summary>
    public IEnumerable<ProcessingTaskMedia> GetAllTasks() => _statusTracker.Values;

    /// <summary>
    /// Toggles a queued task between queued and skipped states.
    /// </summary>
    public bool ToggleSkip(Guid taskId)
    {
        if (_statusTracker.TryGetValue(taskId, out var task))
        {
            if (task.Status == ProcessingTaskStatus.Queued)
            {
                task.Status = ProcessingTaskStatus.SkipFromQueue;
                return true;
            }
            else if (task.Status == ProcessingTaskStatus.SkipFromQueue)
            {
                task.Status = ProcessingTaskStatus.Queued;
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Removes a task entry from the live status tracker.
    /// </summary>
    public void RemoveFromTracker(Guid taskId)
    {
        _statusTracker.TryRemove(taskId, out _);
    }

    /// <summary>
    /// Exposes the underlying concurrent dictionary tracking active/queued tasks.
    /// </summary>
    public ConcurrentDictionary<Guid, ProcessingTaskMedia> GetTracker() => _statusTracker;
}