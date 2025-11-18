using dms.Api.DTOs.Common;
using dms.Application.Contracts.Persistence;

namespace dms.Api.Services.Auth
{
    public class MockedUserService : IMockedUserService 
    {
        private readonly List<MockedUser> _users;

        public MockedUserService(IConfiguration configuration)
        {
            _users = configuration.GetSection("MockedUsers")
                .Get<List<MockedUser>>() ?? new List<MockedUser>();
        }

        public UserDto? ValidateCredentials(string email, string password)
        {
            var user = _users.FirstOrDefault(u =>
                u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
                u.Password == password);

            if (user == null)
                return null;

            return new UserDto
            {
                Id = Guid.Parse(user.Id),
                Email = user.Email,
                Name = user.Name,
                Role = user.Role
            };
        }

        public UserDto? GetUserByEmail(string email)
        {
            var user = _users.FirstOrDefault(u =>
                u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

            if (user == null)
                return null;

            return new UserDto
            {
                Id = Guid.Parse(user.Id),
                Email = user.Email,
                Name = user.Name,
                Role = user.Role
            };
        }

        public UserDto? GetUserById(Guid id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id.ToString());

            if (user == null)
                return null;

            return new UserDto
            {
                Id = Guid.Parse(user.Id),
                Email = user.Email,
                Name = user.Name,
                Role = user.Role
            };
        }

        public IEnumerable<UserDto> GetAllUsers()
        {
            return _users.Select(u => new UserDto
            {
                Id = Guid.Parse(u.Id),
                Email = u.Email,
                Name = u.Name,
                Role = u.Role
            });
        }
        private class MockedUser
        {
            public string Id { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;
        }
    }
}
