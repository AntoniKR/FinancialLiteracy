using FinancialLiteracy.Data;
using FinancialLiteracy.DTOs.Auth;
using FinancialLiteracy.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FinancialLiteracy.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly FinancialDbContext _db;
        private readonly IPasswordHasher<User> _hasher;

        public AuthService(IPasswordHasher<User> hasher, FinancialDbContext db)
        {
            _hasher = hasher;
            _db = db;
        }

        public async Task<UserResponse?> RegisterAsync(RegisterRequest request)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            var existingUser = await _db.Users.AnyAsync(x => x.Email == email);
            if (existingUser)
                return null;

            var user = new User
            {
                Email = email,
                PasswordHash = string.Empty,
                Name = request.Name
            };
            var passwordHash = _hasher.HashPassword(user, request.Password);
            user.PasswordHash = passwordHash;

            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return ToResponse(user);
        }

        public async Task<LoginResponse?> LoginAsync(LoginRequest request)
        {
            var email = request.Email.Trim().ToLowerInvariant();
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user is null)
                return null;

            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

            if (result == PasswordVerificationResult.Failed)
                return null;

            return new LoginResponse("123", new DateTimeOffset());
        }

        private static UserResponse ToResponse(User user) => new
            (user.Id,
             user.Email,
             user.Name);

    }
}
