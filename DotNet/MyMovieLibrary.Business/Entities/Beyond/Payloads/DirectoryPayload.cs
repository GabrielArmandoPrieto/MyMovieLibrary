using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyMovieLibrary.Business.Entities.Beyond.Payloads;

public record DirectoryPayload(string idDirectory, string directory, Bookmark[]? bookmarks = null);
