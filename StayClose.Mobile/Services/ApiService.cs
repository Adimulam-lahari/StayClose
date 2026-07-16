using StayClose.Mobile.Models;
using System.Text;
using System.Text.Json;

namespace StayClose.Mobile.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        public ApiService()
        {
            _httpClient = new HttpClient();

            // ⚠️ Use YOUR Swagger port
            _httpClient.BaseAddress = new Uri("http://localhost:5073/");
        }

        public async Task<string> Login(string email, string password)
        {
            var data = new
            {
                email = email,
                password = password
            };

            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // ✅ FIX HERE
            var response = await _httpClient.PostAsync("api/Auth/login", content);
            Console.WriteLine(response.StatusCode);
            var token = await response.Content.ReadAsStringAsync();
            Console.WriteLine(token);
            Preferences.Set("jwt_token", token);

            return token;
        }





        public async Task<List<DashboardItem>> GetDashboard()
        {
            var token = Preferences.Get("jwt_token", "");

            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            //var response = await _httpClient.GetAsync("dashboard");
            var response = await _httpClient.GetAsync("api/Auth/dashboard");

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<List<DashboardItem>>(json);
        }

        public async Task CreatePulse(string content)
        {
            var request = new
            {
                note = content,
                weather = "Sunny",   // temporary static
                energy = "High"      // temporary static
            };

            var json = JsonSerializer.Serialize(request);

            var response = await _httpClient.PostAsync(
                "api/Auth/pulse",
                new StringContent(json, Encoding.UTF8, "application/json")
            );
            
            Console.WriteLine(_httpClient.BaseAddress + "api/Auth/pulse");

            response.EnsureSuccessStatusCode();
        }

        public async Task<List<DashboardItem>> GetMyPulses()
        {
            var token = Preferences.Get("jwt_token", "");

            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync("api/Auth/my-pulses");

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<List<DashboardItem>>(json);
        }

        public async Task<string> GetMyCapsules()
        {
            var token = Preferences.Get("jwt_token", "");

            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync("api/Auth/my-capsules");

            return await response.Content.ReadAsStringAsync();
        }


        public async Task<List<CapsuleItem>> GetCapsules()
        {
            var token = Preferences.Get("jwt_token", "");

            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.GetAsync("api/Auth/capsules");

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<List<CapsuleItem>>(json);
        }


    }
}