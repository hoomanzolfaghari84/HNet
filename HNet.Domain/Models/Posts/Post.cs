using HNet.Domain.Models;
using HNet.Social.Domain.Models.Posts.Entities;
using HNet.Social.Domain.Models.Posts.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Domain.Models.Posts;


public class Post : AggregateRoot<Guid>
{
    public Guid AuthorProfileId { get; private set; }
    public Guid UserId { get; private set; } // The user that is the owner of this profile.
                                             // including to make checks not need to load a profile
    public PostContent Content { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? EditedAt { get; private set; }

    private readonly List<Guid> _likes = []; // Guid here is profile id
    public IReadOnlyCollection<Guid> Likes => _likes.AsReadOnly();

    private readonly List<Comment> _comments = [];
    public IReadOnlyCollection<Comment> Comments => _comments.AsReadOnly();
    private Post() { }

    public Post(Guid id, Guid authorProfileId, Guid userId, PostContent content)
    {
        Id = id;
        AuthorProfileId = authorProfileId;
        UserId = userId;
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

    public void Like(Guid profileId)
    {
         if (!_likes.Contains(profileId)) _likes.Add(profileId);
         else _likes.Remove(profileId);
    }

    public void Unlike(Guid profileId)
    {
        _likes.Remove(profileId);
    }

    public void AddComment(Comment comment)
    {
        if (comment is null) throw new ArgumentNullException(nameof(comment));
        _comments.Add(comment);
    }
}
