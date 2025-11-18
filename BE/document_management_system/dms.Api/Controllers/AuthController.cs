using dms.Api.DTOs.Auth;
using dms.Api.DTOs.Common;
using dms.Api.Services.Auth;
using dms.Api.Services.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dms.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AuthController : BaseController
    {
        private readonly IJwtService _jwtService;
        private readonly IMockedUserService _mockedUserService;

        public AuthController(
            IJwtService jwtService,
            IMockedUserService mockedUserService)
        {
            _jwtService = jwtService;
            _mockedUserService = mockedUserService;
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var user = _mockedUserService.ValidateCredentials(request.Email, request.Password);

            if (user == null)
            {
                return Unauthorized(ApiResponse<object>.FailureResponse(
                    "Invalid email or password"
                ));
            }

            var token = _jwtService.GenerateToken(user);
            var expiresAt = _jwtService.GetTokenExpiration();

            var response = new LoginResponse
            {
                Token = token,
                User = user,
                ExpiresAt = expiresAt
            };

            return Ok(ApiResponse<LoginResponse>.SuccessResponse(
                response,
                "Login successful"
            ));
        }

        [HttpGet("current")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult GetCurrentUser()
        {
            var userId = GetCurrentUserId();
            var email = GetCurrentUserEmail();
            var name = GetCurrentUserName();
            var role = GetCurrentUserRole();

            var user = new UserDto
            {
                Id = userId,
                Email = email,
                Name = name,
                Role = role
            };

            return Ok(ApiResponse<UserDto>.SuccessResponse(user));
        }

        [HttpPost("logout")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        public IActionResult Logout()
        {
            // El logout es manejado en el cliente eliminando el token
            return Ok(ApiResponse<object>.SuccessResponse(
                null,
                "Logged out successfully. Please dispose of the token on the client side."
            ));
        }
    }
}
