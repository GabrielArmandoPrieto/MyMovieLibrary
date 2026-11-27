using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Api.Hubs;

/// <summary>
/// Strongly typed client contract for receiving real-time translation status notifications.
/// </summary>
public interface ITranslationClient
{
    Task OnTranslationStatusChanged(bool isTranslating);
}

/// <summary>
/// SignalR hub exposing translation activity state to connected clients.
/// </summary>
public class TranslationHub : Hub<ITranslationClient>
{
    /// <summary>
    /// Tracks whether an automated translation workflow is currently running.
    /// </summary>
    public static bool IsTranslatingActive { get; set; }

    /// <summary>
    /// Pushes the current translation status to the requesting client.
    /// </summary>
    public async Task RequestTranslationStatus()
    {
        await Clients.Caller.OnTranslationStatusChanged(IsTranslatingActive);
    }
}