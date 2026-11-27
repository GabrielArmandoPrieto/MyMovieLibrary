using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using MyMovieLibrary.Business.Api.Hubs;
using MyMovieLibrary.Common; // For Languages enum and resolveLanguage()

namespace MyMovieLibrary.Business.Services
{
    #region [ Status Enums & Response Models ]
    /// <summary>
    /// Represents the outcome status of a Gemini translation request.
    /// </summary>
    public enum GeminiTranslationStatus
    {
        Success,
        ModelDeprecatedOrNotFound, // Alerts UI/Consumer that the model/URL endpoint needs an update
        ServiceUnavailable,        // Service saturated or rate limit reached after retries
        Error
    }

    /// <summary>
    /// Contains the status and translated text for a single-string translation operation.
    /// </summary>
    public class GeminiSingleTranslationResult
    {
        public GeminiTranslationStatus Status { get; set; }
        public string TranslatedText { get; set; } = string.Empty;
    }

    /// <summary>
    /// Contains the status, season-grouped translations, and optional error details for batch translations.
    /// </summary>
    public class GeminiTranslationResult
    {
        public GeminiTranslationStatus Status { get; set; }
        public Dictionary<int, List<string>> Translations { get; set; } = new();
        public string? ErrorMessage { get; set; }
    }
    #endregion

    /// <summary>
    /// Provides text and episode-guide translation capabilities via the Google Gemini API, with retry handling and SignalR status broadcasts.
    /// </summary>
    public class GeminiTranslationService
    {
        private const int DefaultMaxRetries = 3;
        private const int InitialDelayMs = 1500;

        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly IHubContext<TranslationHub, ITranslationClient> _translationHub;

        #region [ Constructor ]
        /// <summary>
        /// Initializes a new instance of the <see cref="GeminiTranslationService"/> class.
        /// </summary>
        public GeminiTranslationService(
            HttpClient httpClient,
            string apiKey,
            IHubContext<TranslationHub, ITranslationClient> translationHub)
        {
            _httpClient = httpClient;
            _apiKey = apiKey;
            _translationHub = translationHub;
        }
        #endregion

        #region [ GetAvailableModelsAsync (Diagnostics) ]
        /// <summary>
        /// Queries active and supported models directly for the provided API Key.
        /// </summary>
        public async Task<string> GetAvailableModelsAsync()
        {
            try
            {
                var listUrl = $"https://generativelanguage.googleapis.com/v1beta/models?key={_apiKey}";
                var response = await _httpClient.GetAsync(listUrl);
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                return $"{{\"error\": \"Exception while querying available models: {ex.Message}\"}}";
            }
        }
        #endregion

        #region [ TranslateGroupedBySeasonAsync ]
        /// <summary>
        /// Translates a block of text grouped by season to any specified target language using the Languages enum.
        /// </summary>
        public async Task<GeminiTranslationResult> TranslateGroupedBySeasonAsync(
            string rawGroupedText,
            Languages targetLanguage)
        {
            return await TranslateGroupedBySeasonAsync(rawGroupedText, targetLanguage.resolveLanguage());
        }

        /// <summary>
        /// Translates a block of text grouped by season specifying the target language name as free text.
        /// </summary>
        public async Task<GeminiTranslationResult> TranslateGroupedBySeasonAsync(
            string rawGroupedText,
            string targetLanguageName)
        {
            var result = new GeminiTranslationResult();

            if (string.IsNullOrWhiteSpace(rawGroupedText))
            {
                result.Status = GeminiTranslationStatus.Success;
                return result;
            }

            string prompt = $@"Eres un traductor profesional experto en series de televisión, películas, cómics y cultura geek.
Traduce el siguiente bloque de texto al idioma: {targetLanguageName}.

El texto viene organizado por bloques donde la primera línea de cada bloque es el NÚMERO DE LA TEMPORADA, seguido de los textos (títulos o sinopsis) de sus episodios en orden ordinal.

Reglas strictly de traducción:
1. Respeta exactamente los números de temporada y la cantidad de líneas por episodio.
2. Mantén la misma estructura de líneas para que cada posición equivalga al episodio correspondiente.
3. No alteres ni borres la línea que indica el número de la temporada.
4. Conserva nombres propios de personajes o términos icónicos sci-fi/geek cuando sea apropiado para dicho idioma.
5. No agregues introducciones, viñetas extra, ni explicaciones adicionales.

Texto a traducir:
{rawGroupedText}";

            var requestUrl = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3.6-flash:generateContent?key={_apiKey}";

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                },
                safetySettings = new[]
                {
                    new { category = "HARM_CATEGORY_HARASSMENT", threshold = "BLOCK_NONE" },
                    new { category = "HARM_CATEGORY_HATE_SPEECH", threshold = "BLOCK_NONE" },
                    new { category = "HARM_CATEGORY_SEXUALLY_EXPLICIT", threshold = "BLOCK_NONE" },
                    new { category = "HARM_CATEGORY_DANGEROUS_CONTENT", threshold = "BLOCK_NONE" }
                }
            };

            // ----------------------------------------------------------------------------------
            // Retry Logic & SignalR Broadcast
            // ----------------------------------------------------------------------------------
            HttpResponseMessage response = null!;
            int currentDelay = InitialDelayMs;

            try
            {
                TranslationHub.IsTranslatingActive = true;
                await _translationHub.Clients.All.OnTranslationStatusChanged(true);

                for (int attempt = 0; attempt < DefaultMaxRetries; attempt++)
                {
                    var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

                    response = await _httpClient.PostAsync(requestUrl, jsonContent);

                    if (response.IsSuccessStatusCode || ((int)response.StatusCode != 503 && (int)response.StatusCode != 429))
                    {
                        break;
                    }

                    if (attempt < DefaultMaxRetries - 1)
                    {
                        await Task.Delay(currentDelay);
                        currentDelay *= 2;
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                TranslationHub.IsTranslatingActive = false;
                await _translationHub.Clients.All.OnTranslationStatusChanged(false);
            }

            // ----------------------------------------------------------------------------------
            // Response Handling and Status Mapping
            // ----------------------------------------------------------------------------------
            if (!response.IsSuccessStatusCode)
            {
                var errorMsg = await response.Content.ReadAsStringAsync();

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound ||
                    errorMsg.Contains("no longer available") ||
                    errorMsg.Contains("is not found"))
                {
                    result.Status = GeminiTranslationStatus.ModelDeprecatedOrNotFound;
                    result.ErrorMessage = $"The target model or endpoint is no longer supported by Google Gemini API. Details: {errorMsg}";
                    return result;
                }

                if ((int)response.StatusCode == 503 || (int)response.StatusCode == 429)
                {
                    result.Status = GeminiTranslationStatus.ServiceUnavailable;
                    result.ErrorMessage = $"Service temporarily unavailable or rate limited after retries: {errorMsg}";
                    return result;
                }

                result.Status = GeminiTranslationStatus.Error;
                result.ErrorMessage = $"Gemini API Error ({response.StatusCode}): {errorMsg}";
                return result;
            }

            var responseJson = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseJson);

            var responseText = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString() ?? string.Empty;

            result.Status = GeminiTranslationStatus.Success;
            result.Translations = ParseSeasonGroups(responseText);
            return result;
        }
        #endregion

        #region [ TranslateSingleTextAsync ]
        /// <summary>
        /// Translates a single plain text (e.g., movie title, standalone overview) to any specified target language using the Languages enum.
        /// </summary>
        public async Task<GeminiSingleTranslationResult> TranslateSingleTextAsync(
            string rawText,
            Languages targetLanguage)
        {
            return await TranslateSingleTextAsync(rawText, targetLanguage.resolveLanguage());
        }

        /// <summary>
        /// Translates a single plain text specifying the target language name as free text.
        /// </summary>
        public async Task<GeminiSingleTranslationResult> TranslateSingleTextAsync(
            string rawText,
            string targetLanguageName)
        {
            var result = new GeminiSingleTranslationResult();

            if (string.IsNullOrWhiteSpace(rawText))
            {
                result.Status = GeminiTranslationStatus.Success;
                return result;
            }

            string prompt = $@"Eres un traductor profesional experto en cine, televisión, cómics y cultura geek.
Traduce el siguiente texto al idioma: {targetLanguageName}.

Reglas estrictas de traducción:
1. Devuelve únicamente el texto traducido.
2. Conserva nombres propios de personajes, lugares icónicos o términos técnicos cuando corresponda según las convenciones del idioma.
3. No agregues comillas extras, explicaciones, prefijos ni notas adicionales.

Texto a traducir:
{rawText}";

            var requestUrl = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3.6-flash:generateContent?key={_apiKey}";

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                }
            };

            // ----------------------------------------------------------------------------------
            // Retry Logic & SignalR Broadcast
            // ----------------------------------------------------------------------------------
            HttpResponseMessage response = null!;
            int currentDelay = InitialDelayMs;

            try
            {
                TranslationHub.IsTranslatingActive = true;
                await _translationHub.Clients.All.OnTranslationStatusChanged(true);

                for (int attempt = 0; attempt < DefaultMaxRetries; attempt++)
                {
                    var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
                    response = await _httpClient.PostAsync(requestUrl, jsonContent);

                    if (response.IsSuccessStatusCode || ((int)response.StatusCode != 503 && (int)response.StatusCode != 429))
                    {
                        break;
                    }

                    if (attempt < DefaultMaxRetries - 1)
                    {
                        await Task.Delay(currentDelay);
                        currentDelay *= 2;
                    }
                }
            }
            finally
            {
                TranslationHub.IsTranslatingActive = false;
                await _translationHub.Clients.All.OnTranslationStatusChanged(false);
            }

            // ----------------------------------------------------------------------------------
            // Response Handling and Status Mapping
            // ----------------------------------------------------------------------------------
            if (!response.IsSuccessStatusCode)
            {
                var errorMsg = await response.Content.ReadAsStringAsync();

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound ||
                    errorMsg.Contains("no longer available") ||
                    errorMsg.Contains("is not found"))
                {
                    result.Status = GeminiTranslationStatus.ModelDeprecatedOrNotFound;
                    return result;
                }

                if ((int)response.StatusCode == 503 || (int)response.StatusCode == 429)
                {
                    result.Status = GeminiTranslationStatus.ServiceUnavailable;
                    return result;
                }

                result.Status = GeminiTranslationStatus.Error;
                return result;
            }

            var responseJson = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseJson);

            var responseText = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString() ?? string.Empty;

            result.Status = GeminiTranslationStatus.Success;
            result.TranslatedText = responseText.Trim();
            return result;
        }
        #endregion

        #region [ ParseSeasonGroups ]
        /// <summary>
        /// Parses plain-text season blocks into a dictionary mapping season numbers to ordered episode strings.
        /// </summary>
        private Dictionary<int, List<string>> ParseSeasonGroups(string rawResponseText)
        {
            var groupedResult = new Dictionary<int, List<string>>();
            var blocks = rawResponseText.Split(new[] { "\r\n\r\n", "\n\n" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var block in blocks)
            {
                var lines = block.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None)
                                 .Where(l => !string.IsNullOrWhiteSpace(l))
                                 .ToList();

                if (lines.Count == 0) continue;

                if (int.TryParse(lines[0].Trim(), out int seasonNumber))
                {
                    var episodes = lines.Skip(1).ToList();
                    groupedResult[seasonNumber] = episodes;
                }
            }

            return groupedResult;
        }

        //private Dictionary<int, List<string>> ParseSeasonGroups(string rawJson)
        //{
        //    var dict = new Dictionary<int, List<string>>();

        //    if (string.IsNullOrWhiteSpace(rawJson))
        //    {
        //        return dict;
        //    }

        //    // Sanitize in case the response is wrapped in a markdown code block
        //    var sanitizedJson = rawJson.Replace("```json", "").Replace("```", "").Trim();

        //    // Deserialize as a string-keyed dictionary to tolerate "1", "2", etc.
        //    var parsedDict = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(sanitizedJson, new JsonSerializerOptions
        //    {
        //        PropertyNameCaseInsensitive = true
        //    });

        //    if (parsedDict != null)
        //    {
        //        foreach (var kvp in parsedDict)
        //        {
        //            if (int.TryParse(kvp.Key, out int seasonNumber))
        //            {
        //                dict[seasonNumber] = kvp.Value ?? new List<string>();
        //            }
        //        }
        //    }

        //    return dict;
        //}
        #endregion
    }
}
