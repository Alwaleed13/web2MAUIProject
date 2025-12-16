using System.Net.Http.Json;
using web2MAUIProject.Models;

namespace web2MAUIProject.Services;

public class ApiService
{
    private readonly HttpClient _client;
    private const string BaseUrl = "https://localhost:7138/";

    public ApiService()
    {
        var handler = new HttpClientHandler();
        handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;

        _client = new HttpClient(handler)
        {
            BaseAddress = new Uri(BaseUrl)
        };
    }

    public async Task<bool> Login(string username, string password)
    {
        try
        {
            var response = await _client.PostAsJsonAsync("api/login",
                new { Username = username, Password = password });
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<List<Item>> GetItems(string category = null)
    {
        try
        {
            string url = "api/items";
            if (!string.IsNullOrEmpty(category))
            {
                url += $"?category={category}";
            }
            return await _client.GetFromJsonAsync<List<Item>>(url);
        }
        catch { return new List<Item>(); }
    }

    public async Task<bool> BuyItem(int itemId, string username)
    {
        try
        {
            var request = new { ItemId = itemId, UserName = username };
            var response = await _client.PostAsJsonAsync("api/buy", request);
            return response.IsSuccessStatusCode;
        }
        catch { return false; }
    }
}