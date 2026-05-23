using HNet.BlazorApp.DTO;
using HNet.BlazorApp.Options;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.Extensions.Options;

namespace HNet.BlazorApp.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;
        private readonly AuthTokenService _jwtService;
        public AuthService(HttpClient httpClient,
            AuthTokenService jwtService
            //IOptions<APISettings> apiOptions
            )
        {
            _httpClient = httpClient;
            //_httpClient.BaseAddress = new Uri($"{apiOptions.Value.AuthHostAddress}/api/auth/");

            _jwtService = jwtService;
        }


        public async Task<ServiceResult> Login(LoginRequest request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("login", request);
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return ServiceResult.Fail($"Login failed: {response.StatusCode} - {error}");
                }

                var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                if (result is null) return ServiceResult.Fail("Authentication Failed");
                await _jwtService.SaveTokenAsync(result.Token);
                    return ServiceResult.Ok();
            }
            catch (Exception ex)
            {
                return ServiceResult.Fail($"Server error: {ex.Message}");
            }

        }

        public async Task<ServiceResult> Register(RegisterRequest request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("register", request);
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return ServiceResult.Fail($"Register failed: {response.StatusCode} - {error}");
                }

                return ServiceResult.Ok();
            }
            catch (Exception ex)
            {
                return ServiceResult.Fail($"Server error: {ex.Message}");
            }

        }

        

    }
}
