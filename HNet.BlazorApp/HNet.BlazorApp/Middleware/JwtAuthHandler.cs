using HNet.BlazorApp.Services;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace HNet.BlazorApp.Middleware
{
    public class JwtAuthHandler : DelegatingHandler
    {
        private readonly AuthTokenService _jwtService; // Better to use a separate token storage class

        public JwtAuthHandler(AuthTokenService jwtService)
        {
            _jwtService = jwtService;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = await _jwtService.GetTokenAsync();
            if (!string.IsNullOrEmpty(token))
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
           
            return await base.SendAsync(request, cancellationToken);
        }
    }
}
