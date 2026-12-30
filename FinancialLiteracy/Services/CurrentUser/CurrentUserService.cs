using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace FinancialLiteracy.Services.CurrentUser
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid UserId
        {
            get
            {
                var sub = _httpContextAccessor.HttpContext?
                        .User.FindFirstValue(JwtRegisteredClaimNames.Sub);
                if(!Guid.TryParse(sub, out var userId))
                {
                    throw new InvalidOperationException(
                        "Unable to determine current user Id");
                }
                return userId;
            }
        }
    }
}
