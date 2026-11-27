using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Api.Hubs;

/// <summary>
/// SignalR hub that broadcasts background media processing task updates to connected clients.
/// </summary>
public class MediaQueueHub : Hub
{
    private readonly SystemCore systemCore;

    #region [ Constructor ]
    /// <summary>
    /// Initializes a new instance of the <see cref="MediaQueueHub"/> class.
    /// </summary>
    /// <param name="systemCore">Business service providing access to active background task state.</param>
    public MediaQueueHub(SystemCore systemCore)
    {
        this.systemCore = systemCore;
    }
    #endregion

    #region [ RequestActiveTask ]
    /// <summary>
    /// Sends the currently active media task snapshot to the calling client.
    /// </summary>
    public async Task RequestActiveTask()
    {
        var activeTask = systemCore.GetActiveTask();
        await Clients.Caller.SendAsync("TaskProgressUpdated", activeTask);
    }
    #endregion
}