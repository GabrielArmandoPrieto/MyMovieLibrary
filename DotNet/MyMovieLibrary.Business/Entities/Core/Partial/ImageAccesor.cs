using MyMovieLibrary.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Entities.Core;

public class ImageAccesor
{
    public ImageAccesor(object id, ImageType type)
    {
        FileName = $"{type.ToString()}_{id}".Hashcode()!;
    }

    public string FileName { get; }
}
