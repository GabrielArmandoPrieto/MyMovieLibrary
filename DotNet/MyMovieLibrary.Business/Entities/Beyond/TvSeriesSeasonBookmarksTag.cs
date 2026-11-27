using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Beyond;

[Table("TvSeriesSeasonBookmarksTag")]
[Index("IdBookmark", "IdTvSerieSeason", Name = "IX_TvSeriesSeasonBookmarksTag", IsUnique = true)]
[Index("IdBookmark", Name = "IX_TvSeriesSeasonBookmarksTag_Bookmark_Season")]
public partial class TvSeriesSeasonBookmarksTag
{
    [Key]
    public int IdBookmarkTag { get; set; }

    public int IdTvSerieSeason { get; set; }

    public short IdBookmark { get; set; }

    [ForeignKey("IdBookmark")]
    [InverseProperty("TvSeriesSeasonBookmarksTags")]
    public virtual Bookmark IdBookmarkNavigation { get; set; } = null!;

    [ForeignKey("IdTvSerieSeason")]
    [InverseProperty("TvSeriesSeasonBookmarksTags")]
    public virtual TvSeriesSeason IdTvSerieSeasonNavigation { get; set; } = null!;
}
