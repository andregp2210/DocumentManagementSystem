using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace dms.Api.Controllers
{
    [ApiController]
    public abstract class BaseController : ControllerBase
    {
        protected Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(userIdClaim))
            {
                throw new UnauthorizedAccessException("User not authenticated or token invalid");
            }

            return Guid.Parse(userIdClaim);
        }

        protected string GetCurrentUserEmail()
        {
            var emailClaim = User.FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrEmpty(emailClaim))
            {
                throw new UnauthorizedAccessException("User email not found in token");
            }

            return emailClaim;
        }

        protected string GetCurrentUserRole()
        {
            var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;

            if (string.IsNullOrEmpty(roleClaim))
            {
                throw new UnauthorizedAccessException("User role not found in token");
            }

            return roleClaim;
        }

        protected string GetCurrentUserName()
        {
            var nameClaim = User.FindFirst(ClaimTypes.Name)?.Value;
            return nameClaim ?? "Unknown";
        }


        protected bool IsInRole(string role)
        {
            return User.IsInRole(role);
        }
    }
}
