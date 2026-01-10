using NUnit.Framework;
using CommunityEventSystem.Data;
using CommunityEventSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System;

namespace CommunityEventSystem.Tests.Services
{
    [TestFixture]
    public class VenueTests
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
        public void Venue_CRUD_Operations()
        {
            // CREATE
            var venue = new Venue { Name = "Main Hall", Address = "123 St", Capacity = 100 };
            _context.Venues.Add(venue);
            _context.SaveChanges();

            Assert.That(_context.Venues.Count(), Is.EqualTo(1));

            // READ
            var savedVenue = _context.Venues.First();
            Assert.That(savedVenue.Name, Is.EqualTo("Main Hall"));

            // UPDATE
            savedVenue.Capacity = 200;
            _context.Venues.Update(savedVenue);
            _context.SaveChanges();

            Assert.That(_context.Venues.First().Capacity, Is.EqualTo(200));

            // DELETE
            _context.Venues.Remove(savedVenue);
            _context.SaveChanges();

            Assert.That(_context.Venues.Count(), Is.EqualTo(0));
        }
    }
}
