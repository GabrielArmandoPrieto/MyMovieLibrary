using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.System;

[PrimaryKey("EntityId", "ImageType")]
public partial class PendingDownload
{
    [Key]
    public int EntityId { get; set; }

    [Key]
    public byte ImageType { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string Url { get; set; } = null!;

    [StringLength(200)]
    [Unicode(false)]
    public string FileName { get; set; } = null!;

    public int Attempts { get; set; }
}
