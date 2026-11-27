using MD5Hash;
using MyMovieLibrary.Common.DTOs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace MyMovieLibrary.Common
{
    /// <summary>
    /// Provides utility extension methods for media DTOs, hashing, XML serialization, string manipulation, dates, and language resolution.
    /// </summary>
    public static class BusinessExtensions
    {
        #region [ GetIDs ]
        /// <summary>
        /// Extracts all cast and crew member IDs from the given crew container.
        /// </summary>
        public static string[] GetIDs(this ICrew x) => x!.Cast.Union(x.crew).Select(n => n.Id).ToArray();
        #endregion

        #region [ Hashcode ]
        /// <summary>
        /// Generates a salted MD5 hash for the specified string value, or returns <c>null</c> when empty.
        /// </summary>
        public static string? Hashcode(this string value0)
        {
            if (string.IsNullOrEmpty(value0)) return null;
            return $"{value0}_@_MediaLibrary_Secure_Salt".GetMD5WithSalt("MyMovieSalt22554256@#");
        }
        #endregion

        #region [ SerializeToXml ]
        /// <summary>
        /// Serializes an object instance into an XML string without an XML declaration.
        /// </summary>
        public static string SerializeToXml<T>(this T data, bool indent = true)
        {
            var namespaces = new XmlSerializerNamespaces();
            namespaces.Add("", "");

            var settings = new XmlWriterSettings
            {
                Indent = indent,
                OmitXmlDeclaration = true
            };

            var serializer = new XmlSerializer(typeof(T));
            using var writer = new StringWriter();
            using var xmlWriter = XmlWriter.Create(writer, settings);
            serializer.Serialize(xmlWriter, data, namespaces);
            return writer.ToString();
        }
        #endregion

        #region [ DeserializeFromXml ]
        /// <summary>
        /// Deserializes an XML string into an instance of <typeparamref name="T"/>, returning <c>null</c> on empty input or failure.
        /// </summary>
        public static T DeserializeFromXml<T>(this string xmlString) where T : class
        {
            if (string.IsNullOrWhiteSpace(xmlString)) return null;

            try
            {
                var serializer = new XmlSerializer(typeof(T));
                using var reader = new StringReader(xmlString);

                return (T)serializer.Deserialize(reader);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deserializing XML: {ex.Message}");
                return null;
            }
        }
        #endregion

        #region [ Truncate ]
        /// <summary>
        /// Truncates a string to <paramref name="maxLength"/> characters and appends <paramref name="suffix"/> if shortened.
        /// </summary>
        public static string? Truncate(this string? value, int maxLength, string suffix = "...")
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength).Trim() + suffix;
        }
        #endregion

        #region [ IsNullOrEmpty ]
        /// <summary>
        /// Indicates whether the specified string is <c>null</c> or an empty string.
        /// </summary>
        public static bool IsNullOrEmpty(this string? value)
        {
            return string.IsNullOrEmpty(value);
        }
        #endregion

        #region [ MediaTypeFallbackValue ]
        /// <summary>
        /// Returns the item's <see cref="MediaTypes"/> value when set, or falls back to <paramref name="fallbackValue"/>.
        /// </summary>
        public static MediaTypes GetMediaTypeFallbackValue(this ISearchItem objRef, MediaTypes fallbackValue)
        {
            if (!objRef.MediaType.HasValue || objRef.MediaType.Value == MediaTypes.NotSet) return fallbackValue;
            return objRef.MediaType.Value;
        }
        #endregion

        #region [ asInt ]
        /// <summary>
        /// Converts a nullable <see cref="DateOnly"/> to a <c>yyyyMMdd</c> integer, or <see cref="int.MaxValue"/> when <c>null</c>.
        /// </summary>
        public static int asInt(this DateOnly? date)
        {
            if (!date.HasValue) { return int.MaxValue; }
            return int.Parse(date.Value.ToString("yyyyMMdd"));
        }

        /// <summary>
        /// Converts a <see cref="DateOnly"/> to a <c>yyyyMMdd</c> integer, or <see cref="int.MaxValue"/> when equal to <see cref="DateOnly.MinValue"/>.
        /// </summary>
        public static int asInt(this DateOnly date)
        {
            if (date == DateOnly.MinValue) { return int.MaxValue; }
            return int.Parse(date.ToString("yyyyMMdd"));
        }
        #endregion

        #region [ resolveLanguage ]
        /// <summary>
        /// Resolves a <see cref="Languages"/> enum member into its target language label used for prompts and display.
        /// </summary>
        public static string resolveLanguage(this Languages language)
        {
            return language switch
            {
                Languages.es => "español latinoamericano",
                //Languages.Portuguese => "portugués neutro / de Brasil",
                Languages.en => "inglés",
                //Languages.French => "francés",
                //Languages.Italian => "italiano",
                _ => language.ToString().ToLower()
            };
        } 
        #endregion
    }
}
