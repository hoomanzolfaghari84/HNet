using HNet.Social.Domain.Models.Profiles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Infrastructure.Persistence.Configurations
{
    public sealed class ProfileConfig : IEntityTypeConfiguration<Profile>
    {
        public void Configure(EntityTypeBuilder<Profile> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.UserId).IsRequired();

            builder.OwnsOne(x => x.Privacy, p =>
            {
                p.Property(x => x.IsPrivate).HasColumnName("IsPrivate");
            });

            //builder.HasIndex(p => new { p.UserId, p.ProfileName }).IsUnique();
            builder.HasIndex(p => p.ProfileName).IsUnique();

            builder.Property(x => x.Description);
        }
    }
}
