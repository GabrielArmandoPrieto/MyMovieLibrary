using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace MyMovieLibrary.Business;

/// <summary>
/// Downloads remote images, converts them to WebP format, and saves them under a configured storage folder.
/// </summary>
public class ImageDownloader
{
    private readonly HttpClient _httpClient;
    private readonly string _basePath;

    #region [ Constructor ]
    /// <summary>
    /// Initializes a new instance of the <see cref="ImageDownloader"/> class using the configured image storage path.
    /// </summary>
    public ImageDownloader(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        // Define the root path where Angular will fetch assets (e.g., wwwroot/images/cast)
        _basePath = config["Storage:ImagesPath"] ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
    }
    #endregion

    #region [ Process ]
    /// <summary>
    /// Downloads an image from the specified URL, ensures the target folder exists, and saves it as a WebP file.
    /// </summary>
    public async Task<bool> Process(string url, string fileNameWithoutExtension, string folder, CancellationToken ct)
    {
        try
        {
            // 1. Download the raw image bytes
            var response = await _httpClient.GetAsync(url, ct);
            if (!response.IsSuccessStatusCode) return false;

            var imageBytes = await response.Content.ReadAsByteArrayAsync(ct);

            // 2. Ensure the target directory exists
            var targetDirectory = Path.Combine(_basePath, folder);
            if (!Directory.Exists(targetDirectory)) Directory.CreateDirectory(targetDirectory);

            // 3. Process and save as WebP
            // fileName represents the actor/movie identifier
            var finalPath = Path.Combine(targetDirectory, $"{fileNameWithoutExtension}.webp");

            using (var image = Image.Load(imageBytes))
            {
                // Optional: Resize here if thumbnails are needed
                // image.Mutate(x => x.Resize(300, 0)); 

                await image.SaveAsWebpAsync(finalPath, ct);
            }

            return true;
        }
        catch (Exception ex)
        {
            // Log the error (important when running inside a background worker)
            Console.WriteLine($"Error downloading image {url}: {ex.Message}");
            return false;
        }
    }
    #endregion
}