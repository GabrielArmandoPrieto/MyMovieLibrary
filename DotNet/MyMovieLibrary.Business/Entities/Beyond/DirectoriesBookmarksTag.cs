using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Beyond;

[Table("DirectoriesBookmarksTag")]
[Index("IdDirectory", "IdBookmark", Name = "IX_DirectoriesBookmarksTag", IsUnique = true)]
public partial class DirectoriesBookmarksTag
{
    [Key]
    public int IdBookmarkTag { get; set; }

    public int IdDirectory { get; set; }

    public short IdBookmark { get; set; }

    [ForeignKey("IdBookmark")]
    [InverseProperty("DirectoriesBookmarksTags")]
    public virtual Bookmark IdBookmarkNavigation { get; set; } = null!;

    [ForeignKey("IdDirectory")]
    [InverseProperty("DirectoriesBookmarksTags")]
    public virtual Directory IdDirectoryNavigation { get; set; } = null!;
}
