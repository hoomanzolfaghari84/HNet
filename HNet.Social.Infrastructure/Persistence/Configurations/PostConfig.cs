using HNet.Social.Domain.Models.Posts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Infrastructure.Persistence.Configurations
{
    public sealed class PostConfig : IEntityTypeConfiguration<Post>
    {
        public void Configure(EntityTypeBuilder<Post> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.AuthorProfileId).IsRequired();

            builder.OwnsOne(x => x.Content, c =>
            {
                c.Property(x => x.Text).HasColumnName("Content").IsRequired();
            });

            builder.Property(x => x.CreatedAt);
            builder.Property(x => x.EditedAt);
        }
    }
}
