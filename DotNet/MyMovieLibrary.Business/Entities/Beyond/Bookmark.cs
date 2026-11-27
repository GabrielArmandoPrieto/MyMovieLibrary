using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Beyond;

[Index("Bookmark1", Name = "IX_Bookmarks", IsUnique = true)]
public partial class Bookmark
{
    [Key]
    public short IdBookmark { get; set; }

    [Column("Bookmark")]
    [StringLength(150)]
    [Unicode(false)]
    public string Bookmark1 { get; set; } = null!;

    [StringLength(2000)]
    [Unicode(false)]
    public string? Notes { get; set; }

    [InverseProperty("IdBookmarkNavigation")]
    public virtual ICollection<BookmarksSpecsByLanguage> BookmarksSpecsByLanguages { get; set; } = new List<BookmarksSpecsByLanguage>();

    [InverseProperty("IdBookmarkNavigation")]
    public virtual ICollection<DirectoriesBookmarksTag> DirectoriesBookmarksTags { get; set; } = new List<DirectoriesBookmarksTag>();

    [InverseProperty("IdBookmarkNavigation")]
    public virtual ICollection<MoviesBookmarksTag> MoviesBookmarksTags { get; set; } = new List<MoviesBookmarksTag>();

    [InverseProperty("IdBookmarkNavigation")]
    public virtual ICollection<TvSeriesBookmarksTag> TvSeriesBookmarksTags { get; set; } = new List<TvSeriesBookmarksTag>();

    [InverseProperty("IdBookmarkNavigation")]
    public virtual ICollection<TvSeriesEpisodeBookmarksTag> TvSeriesEpisodeBookmarksTags { get; set; } = new List<TvSeriesEpisodeBookmarksTag>();

    [InverseProperty("IdBookmarkNavigation")]
    public virtual ICollection<TvSeriesSeasonBookmarksTag> TvSeriesSeasonBookmarksTags { get; set; } = new List<TvSeriesSeasonBookmarksTag>();
}
