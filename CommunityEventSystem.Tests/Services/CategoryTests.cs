using NUnit.Framework;
using CommunityEventSystem.Data;
using CommunityEventSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System;

namespace CommunityEventSystem.Tests.Services
{
    [TestFixture]
    public class CategoryTests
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
        public void Category_ShouldBeSettableOnEvent()
        {
            var evt = new Event { Title = "Concert", Category = "Music", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(1), VenueIds = new() };
            _context.Events.Add(evt);
            _context.SaveChanges();

            var savedEvent = _context.Events.First();
            Assert.That(savedEvent.Category, Is.EqualTo("Music"));
            
            // "Edit" Category
            savedEvent.Category = "Arts";
            _context.SaveChanges();
            
            Assert.That(_context.Events.First().Category, Is.EqualTo("Arts"));
        }
    }
}
