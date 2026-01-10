using CommunityEventSystem.Models;

namespace CommunityEventSystem.Services
{
    public interface IBlogService
    {
        IEnumerable<BlogPost> SearchPosts(IEnumerable<string> categories, IEnumerable<string> tags, string? author, DateTime? startDate, int page, int pageSize, out int totalPages);
        BlogPost? GetPostBySlug(string slug);
        BlogPost? GetPostById(int id);
        BlogPost? GetNextPost(int currentId);
        BlogPost? GetPreviousPost(int currentId);
        List<string> GetCategories();
        List<string> GetTags();
        
        // Admin Methods
        int CreatePost(BlogPost post);
        void UpdatePost(BlogPost post);
        void DeletePost(int id);
        List<BlogPost> GetAllPosts(); // For Admin List
    }
}
