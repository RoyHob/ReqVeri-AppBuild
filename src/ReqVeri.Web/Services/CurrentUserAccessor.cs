using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using ReqVeri.Application.Projects;

namespace ReqVeri.Web.Services;

/// <summary>Turns the signed-in principal into the <see cref="CurrentUser"/> the services check against.</summary>
public sealed class CurrentUserAccessor(AuthenticationStateProvider authState)
{
    public async Task<CurrentUser> GetAsync()
    {
        var state = await authState.GetAuthenticationStateAsync();
        var principal = state.User;
        var id = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (principal.Identity?.IsAuthenticated != true || string.IsNullOrEmpty(id))
        {
            throw new InvalidOperationException("No user is signed in.");
        }

        var email = principal.FindFirstValue(ClaimTypes.Email) ?? principal.Identity.Name ?? "";
        return new CurrentUser(id, email, principal.IsInRole(Roles.Admin));
    }
}
