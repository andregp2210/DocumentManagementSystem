using dms.Api.DTOs.Common;

namespace dms.Api.Services.JWT
{
    public interface IJwtService
    {
        string GenerateToken(UserDto user);
        bool ValidateToken(string token);
        DateTime GetTokenExpiration();
    }
}
