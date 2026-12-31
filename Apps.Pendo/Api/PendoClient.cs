using Apps.Pendo.Constants;
using Apps.Pendo.Models.Utility.Errors;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Utils.Extensions.Sdk;
using Blackbird.Applications.Sdk.Utils.RestSharp;
using Newtonsoft.Json;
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
        string statusCodePart = $"Status code {(int)response.StatusCode}.";
        
        if (string.IsNullOrWhiteSpace(response.Content))
            return new PluginApplicationException($"{statusCodePart} {response.ErrorMessage ?? "No content returned by Pendo"}");

        try
        {
            var deserialized = JsonConvert.DeserializeObject<ErrorResponse>(response.Content);
            string error = deserialized?.Error ?? 
                           deserialized?.Message ?? 
                           $"{statusCodePart} Couldn't deserialize error. Raw: {response.Content}";
            
            return new PluginApplicationException(error);
        }
        catch (JsonException)
        {
            // Handled below
        }

        return new PluginApplicationException($"Status code {(int)response.StatusCode}. {response.Content}".TrimEnd());
    }
}