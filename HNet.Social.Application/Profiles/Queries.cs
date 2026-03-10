using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Application.Profiles
{
    public sealed record GetProfileQuery(Guid ProfileId);
    public sealed record GetProfileByNameQuery(string ProfileName);
    public sealed record GetAllProfilesQuery(Guid? ProfileId = null, Guid? UserId = null);

}
