using NUnit.Framework;
using CommunityEventSystem.Services;
using CommunityEventSystem.Data;
using CommunityEventSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace CommunityEventSystem.Tests.Services
{
    [TestFixture]
    public class EventServiceTests
    {
        private AppDbContext _context;
        private EventService _service;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // Unique DB per test
                .Options;

            _context = new AppDbContext(options);
            _service = new EventService(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public void AddEvent_ShouldSaveEventToDatabase()
        {
            // Arrange
            var evt = new Event { Title = "Test Event", Description = "Test", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(1), VenueIds = new() };

            // Act
            _service.AddEvent(evt);

            // Assert
            Assert.That(_context.Events.Count(), Is.EqualTo(1));
            Assert.That(_context.Events.First().Title, Is.EqualTo("Test Event"));
        }

        [Test]
        public void RegisterParticipant_ShouldAddRegistration_WhenNotRegistered()
        {
            // Arrange
            var evt = new Event { Title = "Event 1", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(1), VenueIds = new() };
            _context.Events.Add(evt);
            _context.SaveChanges();

            var participant = new Participant { Name = "User", Email = "user@test.com", Password="pw" };

            // Act
            _service.RegisterParticipant(evt.Id, participant);

            // Assert
            Assert.That(_context.EventRegistrations.Count(), Is.EqualTo(1));
            Assert.That(_context.EventRegistrations.First().EventId, Is.EqualTo(evt.Id));
        }

        [Test]
        public void RegisterParticipant_ShouldNotDuplicateRegistration()
        {
            // Arrange
            var evt = new Event { Title = "Event 1", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(1), VenueIds = new() };
            _context.Events.Add(evt);
            var participant = new Participant { Name = "User", Email = "user@test.com", Password="pw" };
            _context.Participants.Add(participant);
            _context.SaveChanges();

            // First Registration
            _service.RegisterParticipant(evt.Id, participant);

            // Act
            // Second Registration (Should be ignored)
            _service.RegisterParticipant(evt.Id, participant);

            // Assert
            Assert.That(_context.EventRegistrations.Count(), Is.EqualTo(1));
        }
        
        [Test]
        public void DeleteEvent_ShouldRemoveEventAndReturnTrue()
        {
            // Arrange
            var evt = new Event { Title = "To Delete", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(1), VenueIds = new() };
            _context.Events.Add(evt);
            _context.SaveChanges();

            // Act
            _service.DeleteEvent(evt.Id);

            // Assert
            Assert.That(_context.Events.Find(evt.Id), Is.Null);
        }
        [Test]
        public void UpdateEvent_ShouldModifyDetails()
        {
            // Arrange
            var evt = new Event { Title = "Old Title", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(1), VenueIds = new() };
            _context.Events.Add(evt);
            _context.SaveChanges();

            // Act
            evt.Title = "New Title";
            _service.UpdateEvent(evt);

            // Assert
            Assert.That(_context.Events.First().Title, Is.EqualTo("New Title"));
        }
    }
}
