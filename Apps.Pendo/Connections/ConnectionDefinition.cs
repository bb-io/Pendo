using Apps.Pendo.Constants;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Connections;

namespace Apps.Pendo.Connections;

public class ConnectionDefinition : IConnectionDefinition
{
    public IEnumerable<ConnectionPropertyGroup> ConnectionPropertyGroups => new List<ConnectionPropertyGroup>
    {
        new()
        {
            Name = "Integration key",
            AuthenticationType = ConnectionAuthenticationType.Undefined,
            ConnectionProperties = new List<ConnectionProperty>
            {
                new(CredsNames.IntegrationKey) { DisplayName = "Integration key", Sensitive = true },
                new(CredsNames.BaseUrl)
                {
                    DisplayName = "Base URL", 
                    DataItems = 
                    [
                        new ConnectionPropertyValue("https://app.pendo.io", "app.pendo.io"),
                        new ConnectionPropertyValue("https://app.eu.pendo.io", "app.eu.pendo.io"),
                        new ConnectionPropertyValue("https://us1.app.pendo.io", "us1.app.pendo.io"),
                        new ConnectionPropertyValue("https://app.jpn.pendo.io", "app.jpn.pendo.io"),
                        new ConnectionPropertyValue("https://app.au.pendo.io", "app.au.pendo.io"),
                    ]
                }
            }
        }
    };

    public IEnumerable<AuthenticationCredentialsProvider> CreateAuthorizationCredentialsProviders(
        Dictionary<string, string> values) => values.Select(x => new AuthenticationCredentialsProvider(x.Key, x.Value)
        ).ToList();
}