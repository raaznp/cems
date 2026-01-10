using NUnit.Framework;
using CommunityEventSystem.Services;
using CommunityEventSystem.Data;
using CommunityEventSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace CommunityEventSystem.Tests.Services
{
    [TestFixture]
    public class BlogServiceTests
    {
        private AppDbContext _context;
        private BlogService _service;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);
            _service = new BlogService(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public void CreatePost_ShouldFail_WhenContentIsTooShort()
        {
            // Arrange
            var post = new BlogPost
            {
                Title = "Short Post",
                Content = "Too short", // < 500 words
                Author = "Admin",
                Date = DateTime.Now,
                Category = "Tech",
                Slug = "short-post",
                Excerpt = "Short excerpt"
            };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => _service.CreatePost(post));
        }

        [Test]
        public void CreatePost_ShouldSucceed_WhenContentIsValid()
        {
            // Arrange
            // Generate > 500 words
            var content = string.Join(" ", Enumerable.Repeat("word", 501));
            var post = new BlogPost
            {
                Title = "Valid Post",
                Content = content,
                Author = "Admin",
                Date = DateTime.Now,
                Category = "Tech",
                Slug = "valid-post",
                Excerpt = "Valid excerpt"
            };

            // Act
            _service.CreatePost(post);

            // Assert
            Assert.That(_context.BlogPosts.Count(), Is.EqualTo(1));
            Assert.That(_context.BlogPosts.First().Title, Is.EqualTo("Valid Post"));
        }

        [Test]
        public void UpdatePost_ShouldModifyExistingPost()
        {
            // Arrange
            var content = string.Join(" ", Enumerable.Repeat("word", 501));
            var post = new BlogPost { Title = "Old Title", Author = "Admin", Content = content, Category = "Tech", Slug = "old", Excerpt = "old" };
            _context.BlogPosts.Add(post);
            _context.SaveChanges();

            // Act
            post.Title = "New Title";
            _service.UpdatePost(post);

            // Assert
            Assert.That(_context.BlogPosts.First().Title, Is.EqualTo("New Title"));
        }

        [Test]
        public void DeletePost_ShouldRemovePost()
        {
            // Arrange
            var content = string.Join(" ", Enumerable.Repeat("word", 501));
            var post = new BlogPost { Title = "To Delete", Author = "Admin", Content = content, Category = "Tech", Slug = "del", Excerpt = "del" };
            _context.BlogPosts.Add(post);
            _context.SaveChanges();

            // Act
            _service.DeletePost(post.Id);

            // Assert
            Assert.That(_context.BlogPosts.Count(), Is.EqualTo(0));
        }

        [Test]
        public void SearchPosts_ShouldFilterByAuthor()
        {
            // Arrange
            var content = string.Join(" ", Enumerable.Repeat("word", 501));
            _context.BlogPosts.Add(new BlogPost { Title = "Post 1", Author = "Admin", Content = content, Category = "Tech", Slug = "post-1", Excerpt = "Excerpt 1" });
            _context.BlogPosts.Add(new BlogPost { Title = "Post 2", Author = "Guest", Content = content, Category = "Tech", Slug = "post-2", Excerpt = "Excerpt 2" });
            _context.SaveChanges();

            // Act
            int total;
            var results = _service.SearchPosts(null, null, "Admin", null, 1, 10, out total);

            // Assert
            Assert.That(results.Count(), Is.EqualTo(1));
            Assert.That(results.First().Title, Is.EqualTo("Post 1"));
        }
    }
}
