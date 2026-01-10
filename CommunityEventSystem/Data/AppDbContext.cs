using Microsoft.EntityFrameworkCore;
using CommunityEventSystem.Models;

namespace CommunityEventSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Event> Events { get; set; }
        public DbSet<Venue> Venues { get; set; }
        public DbSet<Person> People { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<BlogPost> BlogPosts { get; set; }
        public DbSet<Participant> Participants { get; set; } // For convenience
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Activity> Activities { get; set; }
        public DbSet<Workshop> Workshops { get; set; }
        public DbSet<Talk> Talks { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<EventRegistration> EventRegistrations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Handle key for EventRegistration (if strictly M:N join entity, 
            // but we defined it with its own Id, so generic default is fine).
            
            // Handle List<string> VenueIds using a Value Converter
            // Storing as commas separated string: "id1,id2"
            modelBuilder.Entity<Event>()
                .Property(e => e.VenueIds)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                );

            // Configure Inheritance (TPH is default, but good to be explicit/aware)
            // People table will have 'Discriminator' column (Participant/Admin)
            // Activities table will have 'Discriminator' column (Workshop/Talk)

            base.OnModelCreating(modelBuilder);
        }
    }
}
