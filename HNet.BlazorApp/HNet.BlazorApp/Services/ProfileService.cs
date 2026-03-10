using HNet.Social.Contracts.DTO;

namespace HNet.BlazorApp.Services
{

    public class IProfileService
    {

    }

    public class ProfileService : IProfileService
    {

        private HttpClient _httpClient;
        public ProfileService(HttpClient httpClient) { _httpClient = httpClient; }

        //public async Task<GetProfileDetialsResponse> GetProfileDetials(Guid profileId)
        //{
        //    HttpResponseMessage response = await _httpClient.GetAsync("/"+profileId);

        //    if (response.IsSuccessStatusCode) {
                
        //    }

        //}
    }

    
}
