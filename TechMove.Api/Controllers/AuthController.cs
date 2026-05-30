using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TechMove.Api.Services;
using TechMove.Core.Auth;
using TechMove.Core.Dtos;

namespace TechMove.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    IOptions<ServiceAuthenticationOptions> serviceAuthenticationOptions,
    IJwtTokenService jwtTokenService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("token")]
    public ActionResult<TokenResponse> CreateToken(TokenRequest request)
    {
        var options = serviceAuthenticationOptions.Value;

        if (!string.Equals(request.Username, options.Username, StringComparison.Ordinal)
            || !string.Equals(request.Password, options.Password, StringComparison.Ordinal))
        {
            return Unauthorized();
        }

        return Ok(jwtTokenService.CreateToken(request.Username));
    }
}