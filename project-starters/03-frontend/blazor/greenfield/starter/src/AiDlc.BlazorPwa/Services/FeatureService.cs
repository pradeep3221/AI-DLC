using System.Net.Http.Json;
using AiDlc.BlazorPwa.Models;

namespace AiDlc.BlazorPwa.Services;

public class FeatureService
{
    private readonly HttpClient _http;

    public FeatureService(HttpClient http) => _http = http;

    public async Task<List<Feature>> GetAllAsync()
    {
        return await _http.GetFromJsonAsync<List<Feature>>("api/v1/features")
               ?? new List<Feature>();
    }

    public async Task<Feature?> GetByIdAsync(string id)
    {
        return await _http.GetFromJsonAsync<Feature>($"api/v1/features/{id}");
    }

    public async Task CreateAsync(Feature feature)
    {
        await _http.PostAsJsonAsync("api/v1/features", feature);
    }

    public async Task DeleteAsync(string id)
    {
        await _http.DeleteAsync($"api/v1/features/{id}");
    }
}
