using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyMovieLibrary.Business.Entities.Beyond;

public partial class Directory
{
    [Key]
    public int IdDirectory { get; set; }

    [Column("Directory")]
    [StringLength(500)]
    [Unicode(false)]
    public string Directory1 { get; set; } = null!;

    public int? ParentId { get; set; }

    [InverseProperty("IdDirectoryNavigation")]
    public virtual ICollection<DirectoriesBookmarksTag> DirectoriesBookmarksTags { get; set; } = new List<DirectoriesBookmarksTag>();

    [InverseProperty("Parent")]
    public virtual ICollection<Directory> InverseParent { get; set; } = new List<Directory>();

    [InverseProperty("IdDirectoryNavigation")]
    public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();

    [ForeignKey("ParentId")]
    [InverseProperty("InverseParent")]
    public virtual Directory? Parent { get; set; }

    [InverseProperty("IdDirectoryNavigation")]
    public virtual ICollection<TvSeries> TvSeries { get; set; } = new List<TvSeries>();

    [InverseProperty("IdDirectoryNavigation")]
    public virtual ICollection<TvSeriesEpisode> TvSeriesEpisodes { get; set; } = new List<TvSeriesEpisode>();

    [InverseProperty("IdDirectoryNavigation")]
    public virtual ICollection<TvSeriesSeason> TvSeriesSeasons { get; set; } = new List<TvSeriesSeason>();
}
