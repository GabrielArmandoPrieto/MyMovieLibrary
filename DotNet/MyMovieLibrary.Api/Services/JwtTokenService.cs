namespace MyMovieLibrary.Api.Services;

using Microsoft.IdentityModel.Tokens;
using MyMovieLibrary.Business.Entities.System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

/// <summary>
/// Generates signed JSON Web Tokens (JWT) for authenticated API users.
/// </summary>
public class JwtTokenService
{
    private readonly IConfiguration _config;

    #region [ Constructor ]
    /// <summary>
    /// Initializes a new instance of the <see cref="JwtTokenService"/> class.
    /// </summary>
    /// <param name="config">Application configuration providing JWT settings.</param>
    public JwtTokenService(IConfiguration config)
    {
        _config = config;
    }
    #endregion

    #region [ GenerateToken ]
    /// <summary>
    /// Creates a 7-day HMAC-SHA256 signed JWT containing user identity and role claims.
    /// </summary>
    /// <param name="user">The authenticated user entity.</param>
    /// <returns>A serialized JWT bearer token string.</returns>
    public string GenerateToken(User user)
    {
        // TODO: Ensure Jwt:SecretKey is supplied via environment variables or secrets in production.
        var secretKey = _config["Jwt:SecretKey"] ?? "AAkALgAAAAAAHYQDEapmEc2byACqAC%2FEWg0AQ1qKHoa7YUST3Lh2Dtp5%2BAAJhamRKwAA";
        var issuer = _config["Jwt:Issuer"] ?? "MyMovieLibraryApi";
        var audience = _config["Jwt:Audience"] ?? "MyMovieLibraryClients";

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Embed core user identifiers and authorization role into the token claims.
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.IdUser.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role2.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    #endregion
}