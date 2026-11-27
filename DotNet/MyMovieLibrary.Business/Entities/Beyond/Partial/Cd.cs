using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Entities.Beyond;

public partial class Cd
{
    [NotMapped]
    public string Title => $"{Letter}{Number}";
}
