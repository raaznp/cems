using System;
using System.Collections.Generic;

namespace CommunityEventSystem.Models
{
    public class BlogPost
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Slug { get; set; }
        public required string Excerpt { get; set; }
        public required string Content { get; set; }
        public required string Author { get; set; }
        public required string Category { get; set; }
        public List<string> Tags { get; set; } = new();
        public DateTime Date { get; set; }
        public string FeaturedImage { get; set; } = "images/hero.png";
    }
}
