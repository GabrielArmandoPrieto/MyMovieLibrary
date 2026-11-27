using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Beyond;

[Table("MoviesBookmarksTag")]
[Index("IdMovie", "IdBookmark", Name = "IX_MoviesBookmarksTag", IsUnique = true)]
[Index("IdBookmark", Name = "IX_MoviesBookmarksTag_Bookmark_Movie")]
public partial class MoviesBookmarksTag
{
    [Key]
    public int IdBookmarkTag { get; set; }

    public int IdMovie { get; set; }

    public short IdBookmark { get; set; }

    [ForeignKey("IdBookmark")]
    [InverseProperty("MoviesBookmarksTags")]
    public virtual Bookmark IdBookmarkNavigation { get; set; } = null!;

    [ForeignKey("IdMovie")]
    [InverseProperty("MoviesBookmarksTags")]
    public virtual Movie IdMovieNavigation { get; set; } = null!;
}
