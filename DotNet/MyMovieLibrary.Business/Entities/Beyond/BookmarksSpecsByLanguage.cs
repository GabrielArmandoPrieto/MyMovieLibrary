using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Beyond;

[PrimaryKey("IdBookmark", "IdLanguage")]
[Table("BookmarksSpecsByLanguage")]
public partial class BookmarksSpecsByLanguage
{
    [Key]
    public short IdBookmark { get; set; }

    [Key]
    public byte IdLanguage { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Bookmark { get; set; }

    [StringLength(2000)]
    [Unicode(false)]
    public string? Notes { get; set; }

    [ForeignKey("IdBookmark")]
    [InverseProperty("BookmarksSpecsByLanguages")]
    public virtual Bookmark IdBookmarkNavigation { get; set; } = null!;
}
