using MyMovieLibrary.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Entities.System;

public partial class MediaTask
{
    public LanguageValues Title2
    {
        get
        {
            if (string.IsNullOrEmpty(Title)) return null;
            return Title!.DeserializeFromXml<LanguageValues>();
        }
    }
}
