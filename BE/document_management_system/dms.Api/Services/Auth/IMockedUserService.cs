using dms.Api.DTOs.Common;

namespace dms.Api.Services.Auth
{
    public interface IMockedUserService
    {
        UserDto? ValidateCredentials(string email, string password);
        UserDto? GetUserByEmail(string email);
        UserDto? GetUserById(Guid id);
        IEnumerable<UserDto> GetAllUsers();
    }
}
