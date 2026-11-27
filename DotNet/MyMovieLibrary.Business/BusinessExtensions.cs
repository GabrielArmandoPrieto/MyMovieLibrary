using HashidsNet;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using MyMovieLibrary.Business.Entities.Beyond;
using MyMovieLibrary.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;
using static MyMovieLibrary.Business.BeyondCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MyMovieLibrary.Business
{
    /// <summary>
    /// Represents a single node in a directory path hierarchy.
    /// </summary>
    public class DirectoryPathNode
    {
        public int IdDirectory { get; set; }
        public string Label { get; set; } = string.Empty;
    }

    /// <summary>
    /// Internal extension methods and helpers for serialization, ID obfuscation, and directory/bookmark queries.
    /// </summary>
    internal static class BusinessExtensions
    {
        #region [ ToXml ]
        /// <summary>
        /// Serializes a language-to-value dictionary into an XML string without XML declaration.
        /// </summary>
        public static string ToXml(this Dictionary<Languages, string>? values)
        {
            if (values?.Count > 0)
            {
                var x = new LanguageValues
                {
                    LanguageValue = values.Select(n => new LanguageValues.LanguageValue_()
                    {
                        language = n.Key,
                        value = n.Value
                    }).ToList()
                };

                return x.SerializeToXml(false);
            }

            return string.Empty;
        }
        #endregion

        private static readonly Hashids _hashids = new Hashids("YourUltraSecretSaltOfMyMovieLibraryHachaDeAceroBendito123!#", 8);

        #region [ EncodeNumber ]
        /// <summary>
        /// Encodes a 32-bit integer identifier into a Hashids string.
        /// </summary>
        public static string EncodeNumber(this int id)
        {
            return _hashids.Encode(id);
        }

        /// <summary>
        /// Encodes a nullable 32-bit integer identifier into a Hashids string, or returns <c>null</c>.
        /// </summary>
        public static string? EncodeNumber(this int? id)
        {
            if (!id.HasValue) return null;
            return _hashids.Encode(id.Value);
        }

        /// <summary>
        /// Encodes a 16-bit integer identifier into a Hashids string.
        /// </summary>
        public static string EncodeNumber(this short id)
        {
            return _hashids.Encode(id);
        }

        /// <summary>
        /// Encodes a nullable 16-bit integer identifier into a Hashids string, or returns <c>null</c>.
        /// </summary>
        public static string? EncodeNumber(this short? id)
        {
            if (!id.HasValue) return null;
            return _hashids.Encode(id.Value);
        }
        #endregion

        #region [ DecodeNumber ]
        /// <summary>
        /// Decodes a Hashids string back into its integer identifier, or returns <c>null</c> if invalid.
        /// </summary>
        public static int? DecodeNumber(this string? hash)
        {
            if (hash == null) { return null; }
            try
            {
                var decoded = _hashids.Decode(hash);
                return decoded.Length > 0 ? decoded[0] : null;
            }
            catch
            {
                return null;
            }
        }
        #endregion

        #region [ FullPath ]
        /// <summary>
        /// Resolves the slash-separated full path of a directory from root to leaf using a recursive CTE.
        /// </summary>
        public static string FullPath(this MyMovieLibrary.Business.Entities.Beyond.Directory? directory, BeyondContext context)
        {
            if (directory == null || context == null) return string.Empty;

            var connectionString = context.Database.GetConnectionString();
            if (string.IsNullOrEmpty(connectionString)) return directory.Directory1 ?? string.Empty;

            try
            {
                using var connection = new SqlConnection(connectionString);
                connection.Open();

                using var command = connection.CreateCommand();
                command.CommandText = @"
                    WITH ParentTree AS (
                        SELECT 
                            [IdDirectory], 
                            CAST([Directory] AS NVARCHAR(MAX)) AS [DirectoryName], 
                            [ParentId], 
                            1 AS [Level]
                        FROM [dbo].[Directories]
                        WHERE [IdDirectory] = @id

                        UNION ALL

                        SELECT 
                            d.[IdDirectory], 
                            CAST(d.[Directory] AS NVARCHAR(MAX)), 
                            d.[ParentId], 
                            pt.[Level] + 1
                        FROM [dbo].[Directories] d
                        INNER JOIN ParentTree pt ON d.[IdDirectory] = pt.[ParentId]
                    )
                    SELECT STRING_AGG([DirectoryName], '/') WITHIN GROUP (ORDER BY [Level] DESC)
                    FROM ParentTree;";

                var param = command.CreateParameter();
                param.ParameterName = "@id";
                param.Value = directory.IdDirectory;
                command.Parameters.Add(param);

                var result = command.ExecuteScalar();

                return result is DBNull || result == null ? string.Empty : result.ToString()!;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in FullPath: {ex.Message}");
                return directory.Directory1 ?? string.Empty;
            }
        }
        #endregion

        #region [ GetBookmarksForDirectoryAndAncestors ]
        /// <summary>
        /// Retrieves distinct bookmarks associated with the directory and any of its ancestor directories.
        /// </summary>
        public static async Task<List<MyMovieLibrary.Business.Entities.Beyond.Bookmark>> GetBookmarksForDirectoryAndAncestors(this MyMovieLibrary.Business.Entities.Beyond.Directory? directory, BeyondContext context)
        {
            if (directory == null || context == null) return new();

            var connectionString = context.Database.GetConnectionString();
            if (string.IsNullOrEmpty(connectionString)) return new();

            try
            {
                using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();

                using var command = connection.CreateCommand();
                command.CommandText = @"
                    WITH ParentTree AS (
                        SELECT [IdDirectory], [ParentId]
                        FROM [dbo].[Directories]
                        WHERE [IdDirectory] = @id

                        UNION ALL

                        SELECT d.[IdDirectory], d.[ParentId]
                        FROM [dbo].[Directories] d
                        INNER JOIN ParentTree pt ON d.[IdDirectory] = pt.[ParentId]
                    )
                    SELECT DISTINCT b.*
                    FROM ParentTree pt
                    INNER JOIN [dbo].[DirectoriesBookmarksTag] dbt ON pt.[IdDirectory] = dbt.[IdDirectory]
                    INNER JOIN [dbo].[Bookmarks] b ON dbt.[IdBookmark] = b.[IdBookmark];";

                var param = command.CreateParameter();
                param.ParameterName = "@id";
                param.Value = directory.IdDirectory;
                command.Parameters.Add(param);

                var bookmarkIds = new List<int>();
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        bookmarkIds.Add(reader.GetInt16(reader.GetOrdinal("IdBookmark")));
                    }
                }

                if (!bookmarkIds.Any()) return new();

                return await context.Bookmarks
                    .Where(b => bookmarkIds.Contains(b.IdBookmark))
                    .AsNoTracking()
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetBookmarksForDirectoryAndAncestorsAsync: {ex.Message}");
                return new();
            }
        }
        #endregion

        #region [ GetDirectoryPayload ]
        /// <summary>
        /// Builds a <see cref="Entities.Beyond.Payloads.DirectoryPayload"/> for the directory, or falls back to <paramref name="chainObj"/> when <c>null</c>.
        /// </summary>
        public static Entities.Beyond.Payloads.DirectoryPayload? GetDirectoryPayload(this Entities.Beyond.Directory? d, BeyondContext context, Entities.Beyond.Payloads.DirectoryPayload? chainObj = null)
        {
            if (d != null)
            {
                var FullPath = d.FullPath(context);
                return new(d.IdDirectory.EncodeNumber(), FullPath);
            }

            return chainObj;
        }
        #endregion

        #region [ GetDirectoryBreadcrumbs ]
        /// <summary>
        /// Returns ordered breadcrumb nodes from the root ancestor down to the specified directory.
        /// </summary>
        public static DirectoryPathNode[] GetDirectoryBreadcrumbs(this MyMovieLibrary.Business.Entities.Beyond.Directory? directory, BeyondContext context)
        {
            var breadcrumbs = new List<DirectoryPathNode>();

            if (directory == null || context == null) return breadcrumbs.ToArray();

            var connectionString = context.Database.GetConnectionString();
            if (string.IsNullOrEmpty(connectionString))
            {
                if (!string.IsNullOrEmpty(directory.Directory1))
                {
                    breadcrumbs.Add(new DirectoryPathNode { IdDirectory = directory.IdDirectory, Label = directory.Directory1 });
                }
                return breadcrumbs.ToArray();
            }

            try
            {
                using var connection = new SqlConnection(connectionString);
                connection.Open();

                using var command = connection.CreateCommand();
                command.CommandText = @"
                    WITH ParentTree AS (
                        SELECT
                            [IdDirectory],
                            CAST([Directory] AS NVARCHAR(MAX)) AS [DirectoryName],
                            [ParentId],
                            1 AS [Level]
                        FROM [dbo].[Directories]
                        WHERE [IdDirectory] = @id

                        UNION ALL

                        SELECT
                            d.[IdDirectory],
                            CAST(d.[Directory] AS NVARCHAR(MAX)),
                            d.[ParentId],
                            pt.[Level] + 1
                        FROM [dbo].[Directories] d
                        INNER JOIN ParentTree pt ON d.[IdDirectory] = pt.[ParentId]
                    )
                    SELECT [IdDirectory], [DirectoryName]
                    FROM ParentTree
                    ORDER BY [Level] DESC;";

                var param = command.CreateParameter();
                param.ParameterName = "@id";
                param.Value = directory.IdDirectory;
                command.Parameters.Add(param);

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    breadcrumbs.Add(new DirectoryPathNode
                    {
                        IdDirectory = reader.GetInt32(0),
                        Label = reader.GetString(1)
                    });
                }

                return breadcrumbs.ToArray();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetDirectoryBreadcrumbs: {ex.Message}");
                if (!string.IsNullOrEmpty(directory.Directory1))
                {
                    breadcrumbs.Add(new DirectoryPathNode { IdDirectory = directory.IdDirectory, Label = directory.Directory1 });
                }
                return breadcrumbs.ToArray();
            }
        }
        #endregion

        #region [ GetCdPayload ]
        /// <summary>
        /// Builds a <see cref="Entities.Beyond.Payloads.CDPayload"/> for the CD, or falls back to <paramref name="chainObj"/> when <c>null</c>.
        /// </summary>
        public static Entities.Beyond.Payloads.CDPayload? GetCdPayload(this Entities.Beyond.Cd? c, Entities.Beyond.Payloads.CDPayload? chainObj = null)
        {
            if (c != null)
            {
                return new Entities.Beyond.Payloads.CDPayload(c.IdCd.EncodeNumber(), c.Title);
            }

            return chainObj;
        }
        #endregion
    }

    /// <summary>
    /// XML serialization container for localized string values.
    /// </summary>
    public class LanguageValues
    {
        #region [ Constructor ]
        /// <summary>
        /// Initializes an empty list of localized value entries.
        /// </summary>
        public LanguageValues()
        {
            LanguageValue = new();
        }
        #endregion

        #region [ Properties ]
        [XmlElement("Value")]
        public List<LanguageValue_> LanguageValue { get; set; }
        #endregion

        /// <summary>
        /// Represents a single localized text value associated with a <see cref="Languages"/> attribute.
        /// </summary>
        public class LanguageValue_
        {
            [XmlAttribute]
            public Languages language { get; set; }

            [XmlText]
            public string value { get; set; }
        }
    }
}