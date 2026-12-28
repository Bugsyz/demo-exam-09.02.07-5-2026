using System.Net.Http;
using System.Net.Http.Json;

namespace MolkombinatPolesieValidator.Services;

public class FullNameClient
{
    private const string Url = "http://localhost:4444/TransferSimulator/fullName";

    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(10) };

    public async Task<string> GetFullNameAsync()
    {
        var response = await _http.GetFromJsonAsync<FullNameResponse>(Url);
        return response?.Value ?? "";
    }
}
