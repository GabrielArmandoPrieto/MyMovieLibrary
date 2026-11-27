namespace MyMovieLibrary.Api.DTOs;

using MyMovieLibrary.Business;

public record CreateDirectoryRequest(string Directory, string? ParentId);

public record UpdateDirectoryRequest(string Directory, string? ParentId);

public record AddEntityToDirectoryRequest(string IdEntity, EntityToAddDirectoryType Type);