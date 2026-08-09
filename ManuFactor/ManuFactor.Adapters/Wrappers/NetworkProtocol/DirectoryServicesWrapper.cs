using System.DirectoryServices.AccountManagement;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ManuFactor.Adapters.Wrappers.NetworkProtocol;

/// <summary>
/// Layer-3 wrapper. Driver (Layer 4): System.DirectoryServices.AccountManagement.
/// LDAP enrichment only (Identity.Directory) - never authorization (Identity.
/// Permissions is app-owned, rev 117). Binds with its own service-account
/// credential (rev 120), not the end user's Windows identity. Failure (stub
/// credentials, unreachable DC, unknown user) is expected and non-fatal - the
/// caller gets nulls back, not an exception; enrichment is best-effort.
/// </summary>
public sealed class DirectoryServicesWrapper(IOptions<LdapOptions> options, ILogger<DirectoryServicesWrapper> logger)
{
    public (string? DisplayName, string? Email, string? Department) TryEnrich(string windowsUsername)
    {
        var ldap = options.Value;
        try
        {
            using var context = new PrincipalContext(
                ContextType.Domain, ldap.Host, ldap.ServiceAccountUsername, ldap.ServiceAccountPassword);
            using var user = UserPrincipal.FindByIdentity(context, IdentityType.SamAccountName, windowsUsername);
            if (user is null)
            {
                logger.LogWarning("LDAP enrichment: {Username} not found against {Host}", windowsUsername, ldap.Host);
                return (null, null, null);
            }

            var department = user.GetUnderlyingObject() is System.DirectoryServices.DirectoryEntry entry
                && entry.Properties.Contains("department")
                ? entry.Properties["department"].Value?.ToString()
                : null;

            return (user.DisplayName, user.EmailAddress, department);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "LDAP enrichment failed for {Username} against {Host} - stub credentials expected to fail until a real service account is supplied", windowsUsername, ldap.Host);
            return (null, null, null);
        }
    }
}
