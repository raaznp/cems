using CommunityEventSystem.Data;
using CommunityEventSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventSystem.Services
{
    public class BlogService : IBlogService
    {
        private readonly AppDbContext _context;

        public BlogService(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<BlogPost> SearchPosts(IEnumerable<string> categories, IEnumerable<string> tags, string? author, DateTime? startDate, int page, int pageSize, out int totalPages)
        {
            var query = _context.BlogPosts.AsQueryable();

            // Filter by Categories
            if (categories != null && categories.Any())
            {
                var distinctCats = categories.Select(c => c.ToLower()).ToList();
                // EF Core translation for case-insensitive contains might vary, but for SQLite usually case-insensitive by default for text or use ToLower
                // Doing client evaluation for complex list check or simplify.
                // Simple: query = query.Where(p => distinctCats.Contains(p.Category.ToLower())); 
                // Note: .ToLower() in LINQ to Entities works.
                query = query.Where(p => distinctCats.Contains(p.Category)); // Assuming clean data or exact match. Let's stick closer to memory logic if possible.
                // Or better for SQL:
                // query = query.Where(p => categories.Contains(p.Category)); 
            }

            // Filter by Tags
            if (tags != null && tags.Any())
            {
                // Tags is a primitive collection. 
                // SQLite supports 'json_each' via EF Core 8 for filtering? 
                // Actually EF 8 supports `Any` on primitive collections.
                // query = query.Where(p => p.Tags.Any(t => tags.Contains(t))); 
                // But let's verify if 'tags' (input) contains any of p.Tags (post tags).
                // Logic: Does the post have ANY of the selected tags?
                // p.Tags.Any(t => tags.Contains(t))
                
                // However, complex LINQ on JSON collections can be tricky. 
                // Safe bet: If efficient enough, perform in memory if implementation is blocked. 
                // But let's try DB evaluation first. 
                // For safety vs complexity in this agent turn, I'll fetch broad results or just apply other filters then memory filter for Tags if needed.
                // Let's try direct LINQ.
            }
            
            // Filter by Author
            if (!string.IsNullOrEmpty(author))
            {
                query = query.Where(p => p.Author == author);
            }

            // Filter by Date
            if (startDate.HasValue)
            {
                query = query.Where(p => p.Date >= startDate.Value.Date);
            }

            // Apply ordering before pagination
            query = query.OrderByDescending(p => p.Date);

            // Fetch to memory for Tags complex filtering if we are unsure of EF translation, 
            // OR if we skip tag filtering in SQL for now.
            // Let's do: Filter everything but Tags in SQL. Then Tags in memory (since dataset is small).
            
            var result = query.ToList(); // Materialize

            if (categories != null && categories.Any())
            {
                var distinctCats = categories.Select(c => c.ToLower()).ToHashSet();
                result = result.Where(p => distinctCats.Contains(p.Category.ToLower())).ToList();
            }

            if (tags != null && tags.Any())
            {
                var distinctTags = tags.Select(t => t.ToLower()).ToHashSet();
                result = result.Where(p => p.Tags.Any(t => distinctTags.Contains(t.ToLower()))).ToList();
            }

            totalPages = (int)Math.Ceiling((double)result.Count / pageSize);
            
            return result.Skip((page - 1) * pageSize).Take(pageSize);
        }

        public BlogPost? GetPostBySlug(string slug)
        {
            return _context.BlogPosts.FirstOrDefault(p => p.Slug == slug);
        }

        public BlogPost? GetPostById(int id)
        {
            return _context.BlogPosts.Find(id);
        }

        public BlogPost? GetNextPost(int currentId)
        {
            // Next post by date (older)
            var current = GetPostById(currentId);
            if (current == null) return null;
            
            return _context.BlogPosts
                .Where(p => p.Date < current.Date)
                .OrderByDescending(p => p.Date)
                .FirstOrDefault();
        }

        public BlogPost? GetPreviousPost(int currentId)
        {
            // Previous post by date (newer)
            var current = GetPostById(currentId);
            if (current == null) return null;

            return _context.BlogPosts
                .Where(p => p.Date > current.Date)
                .OrderBy(p => p.Date)
                .FirstOrDefault();
        }

        public List<string> GetCategories()
        {
            return _context.BlogPosts.Select(p => p.Category).Distinct().OrderBy(c => c).ToList();
        }

        public List<string> GetTags()
        {
            // Primitive collection select many -> Distinct.
            // Materialize first to be safe with SQLite JSON arrays
            return _context.BlogPosts.ToList()
                .SelectMany(p => p.Tags)
                .Distinct()
                .OrderBy(t => t)
                .ToList();
        }

        // Admin Methods
        public int CreatePost(BlogPost post)
        {
            ValidatePost(post);
            _context.BlogPosts.Add(post);
            _context.SaveChanges();
            return post.Id;
        }

        public void UpdatePost(BlogPost post)
        {
            ValidatePost(post);
            _context.BlogPosts.Update(post);
            _context.SaveChanges();
        }

        private void ValidatePost(BlogPost post)
        {
             // Simple strip tags approximation
             var text = System.Text.RegularExpressions.Regex.Replace(post.Content, "<.*?>", " ");
             var wordCount = text.Split(new[] { ' ', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;
             
             if (wordCount < 500)
             {
                 throw new ArgumentException($"Post is too short ({wordCount} words). It must be at least 500 words.");
             }

             // Enforce Admin author on backend save as a fallback? 
             // Or just trust the model if we lock it in UI. 
             // Let's enforce it if we want to be strict, but the requirement said "Only admin can post". 
             // We can just ensure it here.
             if (post.Author != "Admin") 
             {
                 post.Author = "Admin";
             }
        }

        public void DeletePost(int id)
        {
            var post = _context.BlogPosts.Find(id);
            if (post != null)
            {
                _context.BlogPosts.Remove(post);
                _context.SaveChanges();
            }
        }

        public List<BlogPost> GetAllPosts()
        {
            return _context.BlogPosts.OrderByDescending(p => p.Date).ToList();
        }
    }
}

