using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Common.DTOs;

public interface IImage
{
    string? Small { get; }
    string? Large { get; }
}
