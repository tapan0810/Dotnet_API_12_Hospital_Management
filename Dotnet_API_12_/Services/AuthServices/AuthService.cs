using Dotnet_API_12_.Data;
using Dotnet_API_12_.Entities.Dtos.UserDtos;
using Dotnet_API_12_.Entities.Models;
using Dotnet_API_12_.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Dotnet_API_12_.Services.AuthServices
{
    public class AuthService(HospitalContextDb _context,ITokenGenerator _tokenGenerator) : IAuthService
    {

        public async Task<string> Login(loginDto request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x=>x.UserName == request.UserName);

            if (user is null)
                return null;

            if (user.UserName != request.UserName)
                return null;

            if (new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed){
                return null;
            }

            string token = _tokenGenerator.GenerateToken(user);

            return token;
        }

        public async Task<User> Register(RegisterDto request)
        {
            if (await _context.Users.AnyAsync(x => x.UserName == request.UserName))
            {
                return null;
            }

            var user = new User();

            var HashPassword = new PasswordHasher<User>().HashPassword(user, request.Password);

            user.UserName = request.UserName;
            user.PasswordHash = HashPassword;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }
    }
}
