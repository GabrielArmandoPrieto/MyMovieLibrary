using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Beyond;

[Table("TvSeriesEpisodeBookmarksTag")]
[Index("IdBookmark", "IdTvSerieEpisode", Name = "IX_TvSeriesEpisodeBookmarksTag", IsUnique = true)]
[Index("IdBookmark", Name = "IX_TvSeriesEpisodeBookmarksTag_Bookmark_Episode")]
public partial class TvSeriesEpisodeBookmarksTag
{
    [Key]
    public int IdBookmarkTag { get; set; }

    public int IdTvSerieEpisode { get; set; }

    public short IdBookmark { get; set; }

    [ForeignKey("IdBookmark")]
    [InverseProperty("TvSeriesEpisodeBookmarksTags")]
    public virtual Bookmark IdBookmarkNavigation { get; set; } = null!;

    [ForeignKey("IdTvSerieEpisode")]
    [InverseProperty("TvSeriesEpisodeBookmarksTags")]
    public virtual TvSeriesEpisode IdTvSerieEpisodeNavigation { get; set; } = null!;
}
