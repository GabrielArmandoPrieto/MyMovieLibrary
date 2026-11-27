using MyMovieLibrary.Business.Entities.Core;
using MyMovieLibrary.Common;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Queue;

/// <summary>
/// Represents the sequential processing stages of a media crawl task.
/// </summary>
public enum ProcessingTaskMediaStep
{
    BasicInfo,
    Seasons,
    Attachments,
    Done
}

/// <summary>
/// Payload and mutable runtime state for a queued media processing job.
/// </summary>
public record ProcessingTaskMedia(
    Guid Id,
    string? MediaId,
    Dictionary<Languages, string>? Title,
    string? MediaPosterUrl,
    MediaTypes MediaType,
    DateTime PostedOn,
    [property: JsonIgnore] Func<ProcessingTaskMedia, CancellationToken, Task<int>>? customHandler)
{
    public decimal Progress { get; set; } = 0;
    public ProcessingTaskStatus Status { get; set; } = ProcessingTaskStatus.Queued;
    public string? Error { get; set; }
    public DateTime? FinishedOn { get; set; }
    public int? EntityId { get; set; }
    public ProcessingTaskMediaStep Step { get; set; } = ProcessingTaskMediaStep.BasicInfo;
}