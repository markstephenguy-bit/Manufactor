namespace ManuFactor.Adapters.Wrappers.NetworkProtocol;

// Bound from configuration ("Ldap" section). Username/Password ship as
// clearly-fake placeholders in appsettings.json (Mark direct, session 026) -
// standard config layering means user-secrets/env vars override them with a
// real value without any code change.
public sealed class LdapOptions
{
    public required string Host { get; set; }
    public required string ServiceAccountUsername { get; set; }
    public required string ServiceAccountPassword { get; set; }
}
