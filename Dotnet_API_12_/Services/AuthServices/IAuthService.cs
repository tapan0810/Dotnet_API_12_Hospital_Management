using Dotnet_API_12_.Entities.Dtos.UserDtos;
using Dotnet_API_12_.Entities.Models;

namespace Dotnet_API_12_.Services.AuthServices
{
    public interface IAuthService
    {
        public Task<User> Register(RegisterDto request);
        public Task<string> Login(loginDto request);
    }
}
