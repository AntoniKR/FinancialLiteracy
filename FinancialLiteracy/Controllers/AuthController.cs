using FinancialLiteracy.DTOs.Auth;
using FinancialLiteracy.Services.Auth;
using FinancialLiteracy.Services.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace FinancialLiteracy.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost("register")]
        public async Task<ActionResult<UserResponse>> Register(RegisterRequest request)
        {
            var result = await _authService.RegisterAsync(request);
            return result is null ? Conflict() : StatusCode(StatusCodes.Status201Created, result);
        }
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);
            return result is null ? StatusCode(StatusCodes.Status401Unauthorized, result) : Ok(result);
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<ActionResult<UserResponse>> Me()
        {
            if(Guid.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var userId))
            {
                var userResponse = await _authService.GetCurrentUserAsync(userId);
                return userResponse is null
                    ? StatusCode(StatusCodes.Status401Unauthorized, userResponse)
                    : Ok(userResponse);
            }

            return Unauthorized();
        }
        

    }
}
