using MyMovieLibrary.Common.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MyMovieLibrary.Tmdb.DTOs;

public record Job(
    [property: JsonPropertyName("department")] string Department = ""
    //[property: JsonPropertyName("jobs")] string[] Jobs = null!
) : IJob;
