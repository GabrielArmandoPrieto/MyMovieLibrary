using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Core;

[PrimaryKey("IdMediaType", "IdLanguage")]
[Index("MediaType1", Name = "IX_MediaTypes", IsUnique = true)]
public partial class MediaType
{
    [Key]
    public byte IdMediaType { get; set; }

    [Key]
    public byte IdLanguage { get; set; }

    [Column("MediaType")]
    [StringLength(50)]
    [Unicode(false)]
    public string MediaType1 { get; set; } = null!;

    [ForeignKey("IdLanguage")]
    [InverseProperty("MediaTypes")]
    public virtual Language IdLanguageNavigation { get; set; } = null!;
}
