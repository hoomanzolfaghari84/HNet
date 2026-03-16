using System;
using System.Collections.Generic;
using System.Text;

namespace HNet.Social.Domain.Models.Posts.ValueObjects
{
    public sealed class PostContent
    {
        public string Text { get; private set; }

        public PostContent(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Post content cannot be empty.");

            if (text.Length > 5000)
                throw new ArgumentException("Post content exceeds max length (280).");

            Text = text;
        }

        public override bool Equals(object? obj) => obj is PostContent other && Text == other.Text;
        public override int GetHashCode() => Text.GetHashCode();
    }

}

