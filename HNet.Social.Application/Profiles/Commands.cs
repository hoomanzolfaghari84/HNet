using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Application.Profiles
{
    public sealed record RequestFollowCommand(Guid TargetProfileId, Guid FollowerProfileId);
    public sealed record ApproveFollowCommand(Guid TargetProfileId, Guid FollowerProfileId);
    public sealed record CreateProfileCommand(
                        Guid UserId,
                        string ProfileName,
                        bool IsPrivate = false,
                        string? Description = null);
    public sealed record DeleteProfileCommand(Guid UserId, Guid ProfileId);
    public sealed record UpdateProfileCommand(
                        Guid profileId,
                        Guid UserId,
                        string ProfileName,
                        bool IsPrivate = false,
                        string? Description = null);


}
