using NUnit.Framework;
using CommunityEventSystem.Data;
using CommunityEventSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System;

namespace CommunityEventSystem.Tests.Services
{
    [TestFixture]
    public class ActivityTests
    {
        private AppDbContext _context;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public void Activity_ShouldBeAddedToEvent()
        {
            var evt = new Event { Title = "Conference", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(1), VenueIds = new() };
            _context.Events.Add(evt);
            _context.SaveChanges();

            // Add Activity
            // Activity is abstract, so we use Workshop
            var activity = new Workshop { Name = "Keynote", Topic = "Innovation" };
            evt.Activities.Add(activity);
            _context.SaveChanges();

            var savedEvent = _context.Events.Include(e => e.Activities).First();
            Assert.That(savedEvent.Activities.Count, Is.EqualTo(1));
            Assert.That(savedEvent.Activities[0].Name, Is.EqualTo("Keynote"));
            Assert.That(savedEvent.Activities[0].GetActivityType(), Is.EqualTo("Workshop"));

            // Edit Activity
            savedEvent.Activities[0].Name = "Closing Ceremony";
            _context.SaveChanges();
            Assert.That(_context.Events.Include(e => e.Activities).First().Activities[0].Name, Is.EqualTo("Closing Ceremony"));

            // Delete Activity
            evt.Activities.Remove(activity); // Removing from collection
            _context.SaveChanges();
            Assert.That(_context.Events.Include(e => e.Activities).First().Activities.Count, Is.EqualTo(0));
        }
    }
}
