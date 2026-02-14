using Dotnet_API_12_.Entities.Models;

namespace Dotnet_API_12_.Helpers
{
    public interface ITokenGenerator
    {
        string GenerateToken(User user);
    }
}
