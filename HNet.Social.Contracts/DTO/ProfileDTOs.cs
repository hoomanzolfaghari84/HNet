namespace HNet.Social.Contracts.DTO
{
    public sealed record FollowRequest(
                        Guid TargetProfileId,
                        Guid FollowerProfileId);
    public sealed record CreatProfileRequest(string ProfileName,
                                        bool IsPrivate = false,
                                        string? Description = null);
    public sealed record ApproveFollowRequest(
                        Guid TargetProfileId,
                        Guid FollowerProfileId);
    public sealed record UpdateProfileRequest(
        string ProfileName,
        bool IsPrivate = false,
        string? Description = null
        );

    public sealed record GetProfileDetialsResponse(Guid ProfileId,
        string ProfileName,
        bool IsPrivate,
        bool IsFollowed,
        string? Description);

}
