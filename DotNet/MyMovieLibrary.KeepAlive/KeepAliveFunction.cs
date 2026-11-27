using System;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace MyMovieLibrary.KeepAlive
{
    /// <summary>
    /// Azure Function that periodically pings the target web service to prevent cold starts.
    /// </summary>
    public class KeepAliveFunction
    {
        private readonly ILogger<KeepAliveFunction> _logger;
        private static readonly HttpClient _httpClient = new HttpClient();

        /// <summary>
        /// Initializes a new instance of the <see cref="KeepAliveFunction"/> class.
        /// </summary>
        public KeepAliveFunction(ILogger<KeepAliveFunction> logger)
        {
            _logger = logger;
        }

        // 08:58:00 UTC = 03:58 AM Colombia Time (UTC-5)
        /// <summary>
        /// Executes a scheduled HTTP GET request to keep the remote service warm.
        /// </summary>
        [Function("PingAppService")]
        public async Task Run([TimerTrigger("0 58 8 * * *")] TimerInfoSchedule myTimer)
        {
            _logger.LogInformation($"[Keep-Alive] Starting morning ping at: {DateTime.Now}");

            try
            {
                string apiUrl = "https://scontra-001-site2.htempurl.com/swagger/index.html";

                var response = await _httpClient.GetAsync(apiUrl);

                _logger.LogInformation($"[Keep-Alive] Ping sent to {apiUrl}. HTTP Response: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"[Keep-Alive] Error executing ping: {ex.Message}");
            }
        }
    }

    // Internal payload structure for receiving Timer Trigger data in the Isolated worker model
    /// <summary>
    /// Represents timer trigger metadata passed to the isolated Azure Function.
    /// </summary>
    public class TimerInfoSchedule
    {
        /// <summary>
        /// Gets or sets the previous, next, and last-updated schedule timestamps.
        /// </summary>
        public ScheduleStatus? ScheduleStatus { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the trigger invocation ran behind schedule.
        /// </summary>
        public bool IsPastDue { get; set; }
    }

    /// <summary>
    /// Stores execution timestamps for a timer schedule.
    /// </summary>
    public class ScheduleStatus
    {
        /// <summary>
        /// Gets or sets the timestamp of the previous trigger execution.
        /// </summary>
        public DateTime Last { get; set; }

        /// <summary>
        /// Gets or sets the timestamp of the next scheduled trigger execution.
        /// </summary>
        public DateTime Next { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when the schedule status was last updated.
        /// </summary>
        public DateTime LastUpdated { get; set; }
    }
}
