using System.Security.Claims;
using System.Linq; // Needed for .LastOrDefault()

namespace SurgeonQualityDashboard.Services
{
    public class UserAuthService : IUserContext
    {
        // This service will now be instantiated with the current user's ClaimsPrincipal
        private readonly ClaimsPrincipal _user;

        // Constructor now accepts the ClaimsPrincipal
        public UserAuthService(ClaimsPrincipal user) 
        {
            _user = user;
        }

        public bool IsAuthenticated()
        {
            // Checks if the user has an identity and is authenticated
            return _user?.Identity?.IsAuthenticated ?? false;
        }

        public string GetNetworkDomainUsername()
        {
            return _user?.Identity?.Name ?? string.Empty;
        }

        public string GetUsernameWithoutDomain()
        {
            var networkDomainUsername = GetNetworkDomainUsername();
            // Use StringSplitOptions.RemoveEmptyEntries to handle potential issues
            var parts = networkDomainUsername.Split(new[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
            
            return parts.Length > 1 ? parts.Last() : networkDomainUsername;
        }
    }
}
