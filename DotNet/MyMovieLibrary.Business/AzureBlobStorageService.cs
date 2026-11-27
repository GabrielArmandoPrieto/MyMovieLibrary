using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using MyMovieLibrary.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business
{
    /// <summary>
    /// Handles uploading and migrating media blobs in Azure Blob Storage.
    /// </summary>
    public class AzureBlobStorageService
    {
        private readonly BlobContainerClient _containerClient;

        #region [ Constructor ]
        /// <summary>
        /// Initializes the blob container client using the given connection string and container name.
        /// </summary>
        public AzureBlobStorageService(string connectionString, string containerName)
        {
            // Connection string for the target Azure Storage account
            var blobServiceClient = new BlobServiceClient(connectionString);
            _containerClient = blobServiceClient.GetBlobContainerClient(containerName);
        }
        #endregion

        #region [ UploadImageFromUrlAsync ]
        /// <summary>
        /// Downloads an image from <paramref name="sourceUrl"/> and uploads it as WebP to <c>{folder}/{fileName}</c> if it does not already exist.
        /// </summary>
        public async Task<bool> UploadImageFromUrlAsync(string sourceUrl, string fileName, string folder, CancellationToken ct)
        {
            try
            {
                // Combine folder and file name, e.g., "MoviePoster/id_123.webp"
                var blobPath = $"{folder}/{fileName}";
                var blobClient = _containerClient.GetBlobClient(blobPath);

                // Optimization: skip downloading and uploading if the blob already exists in Azure
                if (await blobClient.ExistsAsync(ct)) return true;

                using (var httpClient = new HttpClient())
                {
                    // Stream image content directly from the remote source
                    var response = await httpClient.GetStreamAsync(sourceUrl, ct);

                    var uploadOptions = new BlobUploadOptions
                    {
                        HttpHeaders = new BlobHttpHeaders { ContentType = "image/webp" }
                    };

                    // Upload the image stream to Azure Blob Storage
                    await blobClient.UploadAsync(response, uploadOptions, ct);
                }

                return true;
            }
            catch (Exception ex)
            {
                // Log network or upload failures here if needed
                return false;
            }
        }
        #endregion

        #region [ MigrarNombresActoresAzureAsync ]
        /// <summary>
        /// Migrates legacy named blobs in predefined folders to hashed file names and deletes the originals.
        /// </summary>
        public async Task MigrarNombresActoresAzureAsync()
        {
            // Processes a single virtual folder prefix inside the blob container
            var ProcessFolder = async (string folder) =>
            {
                if (folder.EndsWith('/')) { return; }
                var folderPrefix = $"{folder}/";
                var blobs = _containerClient.GetBlobsAsync(new GetBlobsOptions { Prefix = folderPrefix });

                await foreach (var blobItem in blobs)
                {
                    string fileName = Path.GetFileNameWithoutExtension(blobItem.Name);

                    // Skip blobs that do not match the legacy folder prefix naming pattern
                    if (!fileName.StartsWith(folder, StringComparison.OrdinalIgnoreCase)) continue;

                    var nuevoHash = fileName.Hashcode();

                    // Copy to the hashed destination blob and remove the source blob
                    BlobClient blobOrigen = _containerClient.GetBlobClient($"{folderPrefix}{fileName}");
                    BlobClient blobDestino = _containerClient.GetBlobClient($"{folderPrefix}{nuevoHash}");
                    if (!await blobDestino.ExistsAsync())
                    {
                        await blobDestino.StartCopyFromUriAsync(blobOrigen.Uri);
                    }

                    Console.WriteLine($"{folderPrefix}{fileName} -> {folderPrefix}{nuevoHash}");

                    await blobOrigen.DeleteAsync();
                }
            };

            Console.WriteLine("🚀 Starting migration...");

            try
            {
                var Folders = new string[]
                {
                    "Person",
                    "MovieBackdrop",
                    "MoviePoster"
                };

                foreach (var folder in Folders)
                {
                    await ProcessFolder(folder);
                }

                Console.WriteLine("Migration completed successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
            }
        }
        #endregion
    }
}