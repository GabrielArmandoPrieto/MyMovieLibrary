using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MyMovieLibrary.Business.Entities.Core;
using MyMovieLibrary.Business.Entities.System;
using MyMovieLibrary.Business.Queue;
using MyMovieLibrary.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business
{
    /// <summary>
    /// Represents the outcome of validating user credentials.
    /// </summary>
    public enum ValidateCredentialsResult
    {
        Success,
        InvalidUserPassword,
        TooManyTries,
        Inactive,
        Error
    }

    /// <summary>
    /// Coordinates system-level queue inspection, task history queries, and user credential validation.
    /// </summary>
    public class SystemCore
    {
        private readonly ILogger<SystemCore> _logger;
        private readonly IQueueManager _queue;

        #region [ Constructor ]
        /// <summary>
        /// Initializes a new instance of the <see cref="SystemCore"/> class.
        /// </summary>
        public SystemCore(
            SystemContext systemContext,
            IQueueManager _queue,
            ILogger<SystemCore> _logger)
        {
            SystemContext = systemContext;
            this._queue = _queue;
            this._logger = _logger;
        }
        #endregion

        #region [ Properties ]
        private SystemContext SystemContext { get; }
        #endregion


        #region [ GetActiveTask ]
        /// <summary>
        /// Retrieves the media processing task currently fetching metadata, if any.
        /// </summary>
        public ProcessingTaskMedia? GetActiveTask()
        {
            return _queue.GetTracker()
                .FirstOrDefault(t => t.Value.Status == ProcessingTaskStatus.FetchingData).Value;
        }
        #endregion

        #region [ GetFutureTasks ]
        /// <summary>
        /// Retrieves all queued media processing tasks ordered by creation timestamp.
        /// </summary>
        public IEnumerable<ProcessingTaskMedia> GetFutureTasks()
        {
            return _queue.GetTracker()
                .Where(t => t.Value.Status == ProcessingTaskStatus.Queued)
                .Select(t => t.Value)
                .OrderBy(t => t.PostedOn);
        }
        #endregion

        #region [ CancelFutureTask ]
        /// <summary>
        /// Toggles skip state on a queued task so it is bypassed during execution.
        /// </summary>
        public bool CancelFutureTask(Guid taskId)
        {
            var task = _queue.GetTaskStatus(taskId); // Using the QueueManager native lookup method
            if (task != null && task.Status == ProcessingTaskStatus.Queued)
            {
                _logger.LogInformation($"Canceling future task in memory: {taskId}");
                return _queue.ToggleSkip(taskId);
            }
            return false;
        }
        #endregion

        #region [ ResetFutureTask ]
        /// <summary>
        /// Restores a previously skipped task back into active queue eligibility.
        /// </summary>
        public bool ResetFutureTask(Guid taskId)
        {
            var task = _queue.GetTaskStatus(taskId);
            if (task != null && task.Status == ProcessingTaskStatus.SkipFromQueue)
            {
                _logger.LogInformation($"Resetting skipped task in memory: {taskId}");
                return _queue.ToggleSkip(taskId);
            }
            return false;
        }
        #endregion

        #region [ GetPastTasksAsync ]
        /// <summary>
        /// Retrieves a paginated list of completed media tasks ordered by completion date descending.
        /// </summary>
        public async Task<IEnumerable<MediaTask>> GetPastTasksAsync(int page = 1, int pageSize = 50)
        {
            return await SystemContext.MediaTasks
                .AsNoTracking()
                .OrderByDescending(t => t.FinishedOn)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
        #endregion


        #region [ ValidateUserCredentials ]
        /// <summary>
        /// Encapsulates the result and authenticated user (when successful) of a credential validation check.
        /// </summary>
        public record ValidateUserCredentialsResponse(
           ValidateCredentialsResult Result,
           User? user = null);

        /// <summary>
        /// Validates a user's username or email and password against stored account state and lockout rules.
        /// </summary>
        public async Task<ValidateUserCredentialsResponse> ValidateUserCredentials(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return new ValidateUserCredentialsResponse(ValidateCredentialsResult.InvalidUserPassword);
            }

            var user = await SystemContext.Users
                .FirstOrDefaultAsync(u => u.Username.ToLower() == username.Trim().ToLower()
                                       || (u.Email != null && u.Email.ToLower() == username.Trim().ToLower()));

            if (user == null)
            {
                return new ValidateUserCredentialsResponse(ValidateCredentialsResult.InvalidUserPassword);
            }

            if (!user.IsActive)
            {
                return new ValidateUserCredentialsResponse(ValidateCredentialsResult.Inactive);
            }

            if (user.Tries >= 3 && (DateTime.UtcNow - (user.UpdatedAt ?? DateTime.UtcNow)).TotalHours < 12)
            {
                return new ValidateUserCredentialsResponse(ValidateCredentialsResult.TooManyTries);
            }    

            bool isValidPassword = VerifyPassword(password, user.PasswordHash);

            try
            {
                if (!isValidPassword)
                {
                    if (user.Tries >= 3) user.Tries = 0;
                    user.Tries += 1;
                    return new ValidateUserCredentialsResponse(ValidateCredentialsResult.InvalidUserPassword);
                }

                user.Tries = 0;
                return new ValidateUserCredentialsResponse(ValidateCredentialsResult.Success, user);
            }
            
            finally
            {
                user.UpdatedAt = DateTime.UtcNow;
                
            }
        } 
        #endregion

        #region [ Password Verification Helper ]
        /// <summary>
        /// Computes a SHA-256 hex digest for the input password and compares it case-insensitively against the stored hash.
        /// </summary>
        private static bool VerifyPassword(string inputPassword, string storedHash)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(inputPassword));
            var inputHash = Convert.ToHexString(hashedBytes);

            return string.Equals(inputHash, storedHash, StringComparison.OrdinalIgnoreCase);
        }
        #endregion
    }
}
