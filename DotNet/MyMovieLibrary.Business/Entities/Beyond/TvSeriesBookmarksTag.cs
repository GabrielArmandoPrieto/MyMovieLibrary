using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Beyond;

[Table("TvSeriesBookmarksTag")]
[Index("IdBookmark", "IdTvSerie", Name = "IX_TvSeriesBookmarkTag", IsUnique = true)]
[Index("IdBookmark", Name = "IX_TvSeriesBookmarksTag_Bookmark_TvSerie")]
public partial class TvSeriesBookmarksTag
{
    [Key]
    public int IdBookmarkTag { get; set; }

    public int IdTvSerie { get; set; }

    public short IdBookmark { get; set; }

    [ForeignKey("IdBookmark")]
    [InverseProperty("TvSeriesBookmarksTags")]
    public virtual Bookmark IdBookmarkNavigation { get; set; } = null!;

    [ForeignKey("IdTvSerie")]
    [InverseProperty("TvSeriesBookmarksTags")]
    public virtual TvSeries IdTvSerieNavigation { get; set; } = null!;
}
