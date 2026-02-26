using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Domain.Models.Posts;

using Entities;
using HNet.Domain.Models.Posts.ValueObjects;

public class Post : AggregateRoot<Guid>
{
    public Guid AuthorProfileId { get; private set; }
    public PostContent Content { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? EditedAt { get; private set; }

    private readonly List<Guid> _likes = new();
    public IReadOnlyCollection<Guid> Likes => _likes.AsReadOnly();

    private readonly List<Comment> _comments = new();
    public IReadOnlyCollection<Comment> Comments => _comments.AsReadOnly();
    private Post() { }

    public Post(Guid id, Guid authorProfileId, PostContent content)
    {
        Id = id;
        AuthorProfileId = authorProfileId;
        Content = content;
        CreatedAt = DateTime.UtcNow;

        AddDomainEvent(new PostCreated(Id, DateTime.UtcNow));
    }

    public void Edit(PostContent newContent)
    {
        Content = newContent;
        EditedAt = DateTime.UtcNow;
        AddDomainEvent(new PostEdited(Id, DateTime.UtcNow));
    }

    public void Like(Guid userId)
    {
        if (!_likes.Contains(userId)) _likes.Add(userId);
    }

    public void Unlike(Guid userId)
    {
        _likes.Remove(userId);
    }

    public void AddComment(Comment comment)
    {
        if (comment is null) throw new ArgumentNullException(nameof(comment));
        _comments.Add(comment);
    }
}
