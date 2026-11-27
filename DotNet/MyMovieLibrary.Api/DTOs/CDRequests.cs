namespace MyMovieLibrary.Api.DTOs;

using MyMovieLibrary.Business;

public record CreateCdRequest(char Letter, short Number);

public record UpdateCdRequest(char Letter, short Number);

public record AddEntityToCdRequest(string IdEntity, EntityToAddCDType Type);