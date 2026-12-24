using Apps.Pendo.Api;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Connections;
using Blackbird.Applications.Sdk.Common.Invocation;
using RestSharp;

namespace Apps.Pendo.Connections;

public class ConnectionValidator(InvocationContext invocationContext) : BaseInvocable(invocationContext), IConnectionValidator
{
    public async ValueTask<ConnectionValidationResponse> ValidateConnection(
        IEnumerable<AuthenticationCredentialsProvider> creds,
        CancellationToken cancellationToken)
    {
        try
        {
            var client = new PendoClient(creds);
            var request = new RestRequest("v1/token/verify");

            var response = await client.ExecuteAsync(request, cancellationToken);
            bool isValid = response.StatusCode != System.Net.HttpStatusCode.Forbidden;

            return new ConnectionValidationResponse
            {
                IsValid = isValid,
                Message = isValid ? "Success" : response.Content ?? response.ErrorMessage ?? response.StatusCode.ToString(),
            };

        } 
        catch(Exception ex)
        {
            InvocationContext.Logger?.LogError($"Connection validation failed: {ex.Message}", []);

            return new()
            {
                IsValid = false,
                Message = ex.Message
            };
        }

    }
}