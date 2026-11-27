using MyMovieLibrary.Business.Entities.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Queue
{
    /// <summary>
    /// Holds cached lookup dictionaries required when processing media crawl tasks.
    /// </summary>
    public class ProcessMediaTaskBaseTables
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ProcessMediaTaskBaseTables"/> class with preloaded reference maps.
        /// </summary>
        public ProcessMediaTaskBaseTables(
            Dictionary<string, int> genres,
            Dictionary<string, byte> countries,
            Dictionary<string, byte> departments)
        {
            Genres = genres;
            Countries = countries;
            Departments = departments;
        }

        Dictionary<string, int> Genres { get; }
        Dictionary<string, byte> Countries { get; }
        Dictionary<string, byte> Departments { get; }
    }
}