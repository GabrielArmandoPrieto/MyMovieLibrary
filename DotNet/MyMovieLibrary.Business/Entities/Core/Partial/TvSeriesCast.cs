using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Entities.Core;

public partial class TvSeriesCast : IEntityCast
{
    public int Id => IdTvSerie;
}
