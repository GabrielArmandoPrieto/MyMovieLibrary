using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;
using System.Threading;

namespace MyMovieLibrary.Tmdb;

/// <summary>
/// Internal HTTP client wrapper that throttles concurrent requests and retries transient failures or rate limits.
/// </summary>
internal class Http
{
    private readonly string domain = "";
    private readonly string? bearer;
    private readonly HttpClient client;

    // Limit concurrent requests to 20 to avoid triggering TMDB firewall/rate protection
    private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(20, 20);

    #region [ Constructor ]
    /// <summary>
    /// Initializes a new instance of the <see cref="Http"/> client configured with a base domain and optional bearer token.
    /// </summary>
    public Http(string domain, string? bearer)
    {
        this.domain = $"{domain.TrimEnd('/')}/";
        this.bearer = bearer;

        // Keep a dedicated client instance with JSON accept and bearer auth headers
        client = new HttpClient();
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        if (bearer is not null)
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", bearer);
        }
    }
    #endregion

    #region [ Get ]
    /// <summary>
    /// Sends a throttled GET request with optional query parameters and deserializes the JSON payload into <typeparamref name="T"/>.
    /// </summary>
    public async Task<T?> Get<T>(string url, Dictionary<string, string>? queryParams = null) where T : class
    {
        if (typeof(T) == typeof(string))
        {
            throw new ArgumentException("Strings not allowed in generic Get<T>");
        }

        // Wait for an available semaphore slot to prevent request bursts
        await _semaphore.WaitAsync();

        try
        {
            int maxRetries = 5; // Allow additional retry attempts for transient errors
            int delayOnRetryMs = 1500;

            for (int i = 0; i < maxRetries; i++)
            {
                try
                {
                    //Console.WriteLine(getUrl(url, queryParams));
                    HttpResponseMessage response = await client.GetAsync(getUrl(url, queryParams));

                    // Handle HTTP 429 rate limiting using Retry-After or linear backoff
                    if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                    {
                        var retryAfter = response.Headers.RetryAfter?.Delta;
                        // Back off according to Retry-After header or incremental delay
                        await Task.Delay(retryAfter ?? TimeSpan.FromMilliseconds(delayOnRetryMs * (i + 1)));
                        continue;
                    }

                    response.EnsureSuccessStatusCode();

                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    using var contentStream = await response.Content.ReadAsStreamAsync();
                    return await JsonSerializer.DeserializeAsync<T>(contentStream, options);
                }
                catch (HttpRequestException) when (i < maxRetries - 1)
                {
                    await Task.Delay(delayOnRetryMs * (i + 1));
                }
            }
        }
        finally
        {
            _semaphore.Release();
        }

        return default;
    }

    /// <summary>
    /// Sends a throttled GET request and returns the raw response body as a string.
    /// </summary>
    public async Task<string> Get(string url)
    {
        await _semaphore.WaitAsync();
        try
        {
            int maxRetries = 3;
            for (int i = 0; i < maxRetries; i++)
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync(getUrl(url));

                    if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests && i < maxRetries - 1)
                    {
                        await Task.Delay(1500 * (i + 1));
                        continue;
                    }

                    response.EnsureSuccessStatusCode();
                    return await response.Content.ReadAsStringAsync();
                }
                catch (HttpRequestException) when (i < maxRetries - 1)
                {
                    await Task.Delay(1000 * (i + 1));
                }
            }
            throw new HttpRequestException("Max retries reached for string Get");
        }
        finally
        {
            _semaphore.Release();
        }
    }
    #endregion

    #region [ Methods - Private ]
    /// <summary>
    /// Combines the configured domain and relative URL, appending query parameters when present.
    /// </summary>
    private string getUrl(string url, Dictionary<string, string>? queryParams = null)
    {
        string fullUrl = $"{domain}{url.TrimStart('/')}";

        if (queryParams != null && queryParams.Count > 0)
        {
            return QueryHelpers.AddQueryString(fullUrl, queryParams);
        }

        return fullUrl;
    }
    #endregion
}
