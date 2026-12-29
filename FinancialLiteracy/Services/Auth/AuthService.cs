using FinancialLiteracy.Data;
using FinancialLiteracy.DTOs.Auth;
using FinancialLiteracy.Models;
using FinancialLiteracy.Services.JWT;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FinancialLiteracy.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly FinancialDbContext _db;
        private readonly IPasswordHasher<User> _hasher;
        private readonly IJwtService _jwtService;

        public AuthService(IPasswordHasher<User> hasher, FinancialDbContext db, IJwtService jwtService)
        {
            _hasher = hasher;
            _db = db;
            _jwtService = jwtService;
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

            return _jwtService.GenerateToken(user.Id);
        }
        public async Task<UserResponse?> GetCurrentUserAsync(Guid userId)
        {
            var user = await _db.Users
                .Where(u => u.Id == userId)
                .Select(u => new UserResponse
                (
                    u.Id,
                    u.Email,
                    u.Name
                ))
                .FirstOrDefaultAsync();               

            return user;    // Даже если юзер null, будет null
        }
        public async Task<bool> UserExistsAsync(Guid userId)
        {
            return await _db.Users.AnyAsync(u => u.Id == userId);
        }







        private static UserResponse ToResponse(User user) => new
            (user.Id,
             user.Email,
             user.Name);


    }
}
