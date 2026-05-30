using arcana_exchange_cs.Configuration;
using arcana_exchange_cs.DTOs;
using arcana_exchange_cs.Exceptions;
using System.Text.Json;

namespace arcana_exchange_cs.Services;

public class EnkaService(AppOptions options, HttpClient httpClient)
{
    private readonly AppOptions _options = options;
    private readonly HttpClient _httpClient = httpClient;

    public async Task<PlayerInfoResponse> GetPlayerInfoAsync(long uid)
    {
        var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"uid/{uid}?info");

        request.Headers.UserAgent.ParseAdd(
            $"arcana-exchange ({_options.Github})");

        request.Headers.Referrer =
            new Uri(_options.Url);

        var response = await _httpClient.SendAsync(request);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            throw new ExternalApiException("Enka servers return: not found");
        }

        response.EnsureSuccessStatusCode();

        try
        {
            return await response.Content
                       .ReadFromJsonAsync<PlayerInfoResponse>()
                   ?? throw new PlayerNotFoundException(uid);
        }
        catch (JsonException ex)
        {
            throw new ExternalApiException(
                "Enka servers are temporarily unavailable",
                ex);
        }
    }
}
