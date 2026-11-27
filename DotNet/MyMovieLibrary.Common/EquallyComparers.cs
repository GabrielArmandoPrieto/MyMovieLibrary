using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Common
{
    public class EqualComparer_String_OrdinalIgnoreCase : IEqualityComparer<string>
    {
        #region [ Equals ]
        public bool Equals(string x, string y) => ((x ?? string.Empty).Trim()).Equals((y ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase);
        #endregion

        #region [ GetHashCode ]
        public int GetHashCode(string obj)
        {
            return 0;
        }
        #endregion
    }
}
