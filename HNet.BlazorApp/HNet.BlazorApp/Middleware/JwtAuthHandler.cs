using HNet.BlazorApp.Services;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace HNet.BlazorApp.Middleware
{
    public class JwtAuthHandler : DelegatingHandler
    {
        private readonly JwtService _jwtService; // Better to use a separate token storage class

        public JwtAuthHandler(JwtService jwtService)
        {
            _jwtService = jwtService;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = await _jwtService.GetJwtToken();
            if (token is not null)
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
           
            return await base.SendAsync(request, cancellationToken);
        }
    }
}
