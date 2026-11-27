using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[Table("BookmarksTag")]
[Index("BookmarkTag", Name = "IX_BookmarksTag", IsUnique = true)]
public partial class BookmarksTag
{
    [Key]
    public byte IdBookmarkTag { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string BookmarkTag { get; set; } = null!;

    [InverseProperty("IdBookmarkTagNavigation")]
    public virtual ICollection<Bookmark> Bookmarks { get; set; } = new List<Bookmark>();
}
