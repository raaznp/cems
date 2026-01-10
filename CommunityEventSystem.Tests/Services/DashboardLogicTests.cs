using NUnit.Framework;
using CommunityEventSystem.Services;
using CommunityEventSystem.Data;
using CommunityEventSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Collections.Generic;

namespace CommunityEventSystem.Tests.Services
{
    [TestFixture]
    public class DashboardLogicTests
    {
        private AppDbContext _context;
        private EventService _eventService;
        private ContactService _contactService;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);
            _eventService = new EventService(_context);
            _contactService = new ContactService(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public void Dashboard_ShouldCountTotalEventsCorrectly()
        {
            // Arrange
            _context.Events.Add(new Event { Title = "E1", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(1), VenueIds = new() });
            _context.Events.Add(new Event { Title = "E2", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(1), VenueIds = new() });
            _context.SaveChanges();

            // Act
            var count = _eventService.GetAllEvents().Count;

            // Assert
            Assert.That(count, Is.EqualTo(2));
        }

        [Test]
        public void Dashboard_ShouldCountRecentMessages()
        {
            // Arrange
            _context.ContactMessages.Add(new ContactMessage { FirstName = "P1", LastName="L1", Email = "p1@t.com", Message = "Msg1", SubmittedAt = DateTime.Now });
            _context.ContactMessages.Add(new ContactMessage { FirstName = "P2", LastName="L2", Email = "p2@t.com", Message = "Msg2", SubmittedAt = DateTime.Now });
            _context.SaveChanges();

            // Act
            var messages = _contactService.GetAllMessages();

            // Assert
            Assert.That(messages.Count, Is.EqualTo(2));
        }

        [Test]
        public void Dashboard_ShouldTrackRegistrationsPerEvent()
        {
            // Arrange
            var evt = new Event { Title = "E1", StartDate = DateTime.Now, EndDate = DateTime.Now.AddDays(1), VenueIds = new() };
            var p1 = new Participant { Name = "P1", Email = "p1@t.com", Password="pw" };
            var p2 = new Participant { Name = "P2", Email = "p2@t.com", Password = "pw" };
            
            _context.Events.Add(evt);
            _context.Participants.AddRange(p1, p2);
            _context.SaveChanges();

            // Act
            _eventService.RegisterParticipant(evt.Id, p1);
            _eventService.RegisterParticipant(evt.Id, p2);

            var updatedEvent = _eventService.GetEventById(evt.Id);

            // Assert
            Assert.That(updatedEvent.Registrations.Count, Is.EqualTo(2));
        }
    }
}
