using FinancialLiteracy.DTOs.Auth;
using FinancialLiteracy.Services;
using Microsoft.AspNetCore.Mvc;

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
        public async Task<ActionResult<LoginResponse>> Login (LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);
            return result is null ? NotFound() : Ok(result);
        }
        

    }
}
