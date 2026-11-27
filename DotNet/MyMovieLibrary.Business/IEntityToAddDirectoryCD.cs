using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business;

/// <summary>
/// Represents an entity that can be assigned to a virtual directory and/or a physical disc (CD).
/// </summary>
internal interface IEntityToAddDirectoryCD
{
    /// <summary>
    /// Gets or sets the unique identifier of the media entity.
    /// </summary>
    int Id { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the assigned directory, if any.
    /// </summary>
    int? IdDirectory { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the assigned physical disc (CD), if any.
    /// </summary>
    short? IdCd { get; set; }
}