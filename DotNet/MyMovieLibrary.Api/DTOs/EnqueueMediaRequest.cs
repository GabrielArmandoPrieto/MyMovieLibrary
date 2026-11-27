using MyMovieLibrary.Common;

namespace MyMovieLibrary.Api.DTOs;

public record EnqueueMediaRequest(string MediaId, MediaTypes MediaType);
