using Apps.Pendo.Constants;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Utils.Extensions.Sdk;
using Blackbird.Applications.Sdk.Utils.RestSharp;
using RestSharp;

namespace Apps.Pendo.Api;

public class PendoClient : BlackBirdRestClient
{
    public PendoClient(IEnumerable<AuthenticationCredentialsProvider> creds) : base(new()
    {
        BaseUrl = new Uri($"{creds.Get(CredsNames.BaseUrl).Value}/api"),
    })
    {
        this.AddDefaultHeader("x-pendo-integration-key", creds.Get(CredsNames.IntegrationKey).Value);
    }

    protected override Exception ConfigureErrorException(RestResponse response)
    {
        string message = string.IsNullOrWhiteSpace(response.Content)
            ? response.ErrorMessage ?? "No content returned by Pendo"
            : response.Content.Trim().Trim('"');

        return new PluginApplicationException($"Status code {(int)response.StatusCode}. {message}");
    }
}