using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.System;

public partial class MediaTask
{
    [Key]
    public int IdMediaTask { get; set; }

    public byte MediaTaskStatus { get; set; }

    public byte MediaType { get; set; }

    public int? EntityId { get; set; }

    [Column(TypeName = "xml")]
    public string Title { get; set; } = null!;

    [StringLength(500)]
    [Unicode(false)]
    public string? MediaPosterUrl { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime PostedOn { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FinishedOn { get; set; }

    [StringLength(5000)]
    [Unicode(false)]
    public string? Error { get; set; }
}
