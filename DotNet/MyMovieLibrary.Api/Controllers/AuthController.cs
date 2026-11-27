namespace MyMovieLibrary.Api.Controllers;

using Microsoft.AspNetCore.Mvc;
using MyMovieLibrary.Api.DTOs;
using MyMovieLibrary.Api.Services;
using MyMovieLibrary.Business;

/// <summary>
/// Handles user authentication and JWT token issuance for the API.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly SystemCore systemCore;
    private readonly JwtTokenService _jwtTokenService;

    #region [ Constructor ]
    /// <summary>
    /// Initializes a new instance of the <see cref="AuthController"/> class.
    /// </summary>
    /// <param name="systemCore">Business logic service for system users and credential validation.</param>
    /// <param name="jwtTokenService">Service responsible for issuing signed JWT tokens.</param>
    public AuthController(SystemCore systemCore, JwtTokenService jwtTokenService)
    {
        this.systemCore = systemCore;
        _jwtTokenService = jwtTokenService;
    }
    #endregion

    #region [ Login ]
    /// <summary>
    /// Validates user credentials and returns a JWT token along with basic profile metadata on success.
    /// </summary>
    /// <param name="request">Login credentials containing username and password.</param>
    /// <returns>An <see cref="AuthResponse"/> indicating the validation result and token if authenticated.</returns>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            // Reject empty login payloads early using the standard credential validation outcome.
            if (request == null || string.IsNullOrWhiteSpace(request.Username))
            {
                return Ok(new AuthResponse(ValidateCredentialsResult.InvalidUserPassword));
            }

            var Payload = await systemCore.ValidateUserCredentials(request.Username, request.Password);
            if (Payload.Result != ValidateCredentialsResult.Success)
            {
                return Ok(new AuthResponse(Payload.Result));
            }

            // Issue a signed token only after credentials pass business validation.
            var user = Payload.user!;
            var token = _jwtTokenService.GenerateToken(user);

            return Ok(new AuthResponse(
                ValidateCredentialsResult.Success,
                Token: token,
                Username: user.Username,
                Name: user.Name,
                Role: user.Role2.ToString()
            ));
        }
        catch
        {
            return Unauthorized(new AuthResponse(ValidateCredentialsResult.Error));
        }
    }
    #endregion
}