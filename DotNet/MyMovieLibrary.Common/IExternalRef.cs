using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Common
{
    public interface IExternalRef
    {
        string? ImdbId { get; set; }
        int? Tmdbid { get; set; }
    }
}
