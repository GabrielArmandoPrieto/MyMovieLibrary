using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Entities.Core;

public partial class MoviesCast : IEntityCast
{
    public int Id => IdMovie;
}
