using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace CommunityEventSystem.Services
{
    public class CustomAuthenticationStateProvider : AuthenticationStateProvider, IDisposable
    {
        private readonly UserSession _userSession;

        public CustomAuthenticationStateProvider(UserSession userSession)
        {
            _userSession = userSession;
            _userSession.OnChange += StateChanged;
        }

        public override Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var identity = new ClaimsIdentity();

            if (_userSession.IsLoggedIn && _userSession.CurrentPerson != null)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, _userSession.CurrentPerson.Name),
                    new Claim(ClaimTypes.Email, _userSession.CurrentPerson.Email),
                    new Claim(ClaimTypes.NameIdentifier, _userSession.CurrentPerson.Id.ToString())
                };

                if (_userSession.IsAdmin)
                {
                    claims.Add(new Claim(ClaimTypes.Role, "Admin"));
                }
                else
                {
                    claims.Add(new Claim(ClaimTypes.Role, "User"));
                }

                // AuthenticationType string is required for IsAuthenticated to be true
                identity = new ClaimsIdentity(claims, "CustomAuth");
            }

            var user = new ClaimsPrincipal(identity);
            return Task.FromResult(new AuthenticationState(user));
        }

        private void StateChanged()
        {
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }

        public void Dispose()
        {
            _userSession.OnChange -= StateChanged;
        }
    }
}
