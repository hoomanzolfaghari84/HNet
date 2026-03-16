using HNet.Social.Domain.Models.Posts.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Domain.Models.Posts.Entities;

public class Comment
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid AuthorId { get; private set; }
    public PostContent Content { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public Comment(Guid authorId, PostContent content)
    {
        AuthorId = authorId;
        Content = content;
    }
}
