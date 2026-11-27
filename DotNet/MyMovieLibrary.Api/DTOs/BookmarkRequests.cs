namespace MyMovieLibrary.Api.DTOs;

using MyMovieLibrary.Business;

public record CreateBookmarkRequest(string Bookmark, string? Notes);

public record UpdateBookmarkRequest(string Bookmark, string? Notes);

public record AddBookmarkEntityRequest(string IdEntity, EntityToAddDirectoryType Type);

public record RemoveBookmarkEntityRequest(string IdEntity, EntityToAddDirectoryType Type);
