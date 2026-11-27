using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Entities.System;

public enum SystemRole : byte
{
    Guest = 1,
    User = 2,
    Admin = 3
}

public partial class User
{
    [NotMapped]
    public SystemRole Role2 { 
        get
        {
            return (SystemRole)Role;
        }

        set
        {
            Role = (byte)value;
        }
    }
}
