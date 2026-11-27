using MyMovieLibrary.Common;
using MyMovieLibrary.Common.DTOs;
using MyMovieLibrary.Tmdb.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Tmdb;

/// <summary>
/// Specifies supported TMDB image size tokens.
/// </summary>
internal enum ImageSizes
{
    w300,
    w780,
    w1280,
    original
}

/// <summary>
/// Provides helper methods and filters for TMDB image references and crew items.
/// </summary>
internal static class Utilities
{
    #region [ ImageRef ]
    /// <summary>
    /// Returns Image Compliance Business layer...
    /// </summary>
    /// <param name="url"></param>
    /// <param name="smallSize">Defaults w300</param>
    /// <param name="largeSize">Defaults w780</param>
    /// <returns></returns>
    public static IImage? ImageRef(string? url, ImageSizes? smallSize) => ImageRef(url, smallSize, null);

    /// <summary>
    /// Returns Image Compliance Business layer (Small: w300 / Large: w780)...
    /// </summary>
    /// <param name="url"></param>
    /// <returns></returns>
    public static IImage? ImageRef(string? url) => ImageRef(url, null, null);

    /// <summary>
    /// Returns Image Compliance Business layer...
    /// </summary>
    /// <param name="url"></param>
    /// <param name="smallSize">Defaults w300</param>
    /// <param name="largeSize">Defaults w780</param>
    /// <returns></returns>
    public static IImage? ImageRef(string? url, ImageSizes? smallSize, ImageSizes? largeSize) =>
        string.IsNullOrEmpty(url) ? null : new Image(url, smallSize ?? Image.defaultSmall, largeSize ?? Image.defaultLarge);
    #endregion

    /// <summary>
    /// Filters crew items to key departments: Production, Directing, Visual Effects, and Writing.
    /// </summary>
    public static Func<CrewItem, bool> FilterCrewItemBy = n => new string[] { "Production", "Directing", "Visual Effects", "Writing" }.Contains(n.EffectiveDepartment, new EqualComparer_String_OrdinalIgnoreCase());
}

/// <summary>
/// Represents small and large TMDB image URLs implementing <see cref="IImage"/>.
/// </summary>
internal class Image : IImage
{
    /// <summary>
    /// Default size used for small image variants.
    /// </summary>
    public static readonly ImageSizes defaultSmall = ImageSizes.w300;

    /// <summary>
    /// Default size used for large image variants.
    /// </summary>
    public static readonly ImageSizes defaultLarge = ImageSizes.w780;

    /// <summary>
    /// Initializes a new instance of the <see cref="Image"/> class with full TMDB URLs for small and large sizes.
    /// </summary>
    public Image(string url, ImageSizes smallSize = ImageSizes.w300, ImageSizes largeSize = ImageSizes.original)
    {
        var root = "https://image.tmdb.org/t/p/";
        Small = $"{root}{smallSize}{url}";
        Large = $"{root}{largeSize}{url}";
    }

    /// <summary>
    /// Gets the URL for the small image variant.
    /// </summary>
    public string? Small { get; }

    /// <summary>
    /// Gets the URL for the large image variant.
    /// </summary>
    public string? Large { get; }
}
