using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Entities.Beyond;

public partial class TvSeriesSeason : IEntityToAddDirectoryCD
{
    [NotMapped]
    public int Id { get => IdTvSerieSeason; set => IdTvSerieSeason = value; }

    [NotMapped]
    public string? Title { get; set; }

    [NotMapped]
    public string? Overview { get; set; }
}
