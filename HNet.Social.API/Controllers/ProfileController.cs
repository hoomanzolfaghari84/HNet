using HNet.Social.Application.Profiles;
using HNet.Social.Application.Profiles.Handlers;
using HNet.Social.Contracts.DTO;
using Microsoft.AspNetCore.Mvc;


namespace HNet.Social.API.Controllers
{
    // Includes: CRUD + follow + approve + explore + administration
    [ApiController]
    [Route("api/profiles")]
    public sealed class ProfilesController : ControllerBase
    {
        [HttpPost("follow")]
        public async Task<IActionResult> RequestFollow(
            FollowRequest request,
            RequestFollowHandler handler,
            CancellationToken ct)
        {
            await handler.Handle(
                new RequestFollowCommand(
                    request.TargetProfileId,
                    request.FollowerProfileId),
                ct);

            return Ok();
        }

        [HttpPost("approve")]
        public async Task<IActionResult> ApproveFollow(
            ApproveFollowRequest request,
            ApproveFollowHandler handler,
            CancellationToken ct)
        {
            await handler.Handle(
                new ApproveFollowCommand(
                    request.TargetProfileId,
                    request.FollowerProfileId),
                ct);

            return Ok();
        }

        [HttpGet("explore")]
        public async Task<IActionResult> Explore(Guid profileId, CancellationToken ct)
        {
            return Ok(); //TODO complete this function
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProfiles(
            Guid? userId,
            GetProfileHandler handler,
            CancellationToken ct,
            Guid? profileId = null)
        {
            GetAllProfilesQuery query = new GetAllProfilesQuery(profileId, userId);
            var result = await handler.Handle(query, ct); // TODO: conver profile model to preview dto
            return Ok(result);
        }

        [HttpGet("{profileId}")]
        public async Task<IActionResult> GetProfileDetails([FromRoute]Guid profileId, GetProfileHandler handler, CancellationToken ct)
        {
            var result = await handler.Handle(new GetProfileQuery(profileId), ct);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProfile(CreatProfileRequest request, CreateProfileHandler handler, CancellationToken ct)
        {

            // authorize and get id
            Guid userId = Guid.NewGuid(); // REMOVE THIS AND AUTHORIZE
            await handler.Handle(new CreateProfileCommand(
                userId,
                request.ProfileName,
                request.IsPrivate,
                request.Description
                ),
                ct);

            return Ok();
        }

        [HttpPut("{profileId}")]
        public async Task<IActionResult> UpdateProfile([FromRoute] Guid profileId, [FromBody]UpdateProfileRequest request, UpdateProfileHandler handler, CancellationToken ct)
        {
            // authorize and get id
            Guid userId = Guid.NewGuid(); // REMOVE THIS AND AUTHORIZE

            await handler.Handle(new UpdateProfileCommand(profileId,
                            userId,
                            request.ProfileName,
                            request.IsPrivate,
                            request.Description),
                        ct);

            return Ok();
        }

        [HttpDelete("{profileId}")]
        public async Task<IActionResult> DeleteProfile([FromRoute] Guid profileId, DeleteProfileHandler handler, CancellationToken ct)
        {


            // authorize and get id
            Guid userId = Guid.NewGuid(); // REMOVE THIS AND AUTHORIZE

            await handler.Handle(new DeleteProfileCommand(userId ,profileId), ct);

            return Ok();
        }

    }
}
