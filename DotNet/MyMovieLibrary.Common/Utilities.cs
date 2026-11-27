using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Common;

internal static class Utilities
{
    public static DateOnly? TryParseDateOnly(string? dateStr) => DateOnly.TryParse(dateStr, CultureInfo.InvariantCulture, out var date) ? date : null;
}
