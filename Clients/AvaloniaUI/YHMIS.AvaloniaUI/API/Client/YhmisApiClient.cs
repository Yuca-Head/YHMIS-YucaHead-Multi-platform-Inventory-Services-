using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using YHMIS.AvaloniaUI.API.Results;

namespace YHMIS.AvaloniaUI.Api.Client;

public sealed class YhmisApiClient(HttpClient client)
{
    private readonly HttpClient _client = client;


    public async Task<ApiResult<TResponse>> PostAsync<TRequest, TResponse>(
        string uri,
        TRequest request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _client.PostAsJsonAsync(
                uri, request, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<TResponse>(
                    cancellationToken);

                return data is not null
                    ? new ApiResult<TResponse>.Success(data)
                    : new ApiResult<TResponse>.Failure("Empty response.");
            }

            return response.StatusCode switch
            {
                HttpStatusCode.Unauthorized =>
                    new ApiResult<TResponse>.Unauthorized(),

                HttpStatusCode.BadRequest =>
                    new ApiResult<TResponse>.BadRequest(
                        await response.Content.ReadAsStringAsync(cancellationToken)),
                
                HttpStatusCode.NotFound =>
                    new ApiResult<TResponse>.NotFound(),

                _ when (int)response.StatusCode >= 500 =>
                    new ApiResult<TResponse>.ServerError(),

                _ => new ApiResult<TResponse>.Failure(
                    $"HTTP {(int)response.StatusCode}")
            };
        }
        catch (HttpRequestException e)
        {
            return new ApiResult<TResponse>.Failure(e.Message);
        }
    }
}