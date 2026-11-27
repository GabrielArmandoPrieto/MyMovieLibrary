using MyMovieLibrary.Business;

namespace MyMovieLibrary.Api.DTOs;

public record LoginRequest(string Username, string Password);

public record AuthResponse(
    ValidateCredentialsResult result,
    string? Token = null,
    string? RefreshToken = null,
    string? Username = null,
    string? Name = null,
    string? Role = null
);