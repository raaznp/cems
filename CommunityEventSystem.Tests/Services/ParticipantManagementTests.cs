using NUnit.Framework;
using CommunityEventSystem.Data;
using CommunityEventSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System;

namespace CommunityEventSystem.Tests.Services
{
    [TestFixture]
    public class ParticipantManagementTests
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
        public void Participant_CRUD_Operations()
        {
            // CREATE
            var p = new Participant { Name = "New User", Email = "new@test.com", Password = "pw", PhoneNumber = "123" };
            _context.Participants.Add(p);
            _context.SaveChanges();

            Assert.That(_context.Participants.Count(), Is.EqualTo(1));

            // READ
            var savedP = _context.Participants.First();
            Assert.That(savedP.Email, Is.EqualTo("new@test.com"));

            // UPDATE
            savedP.PhoneNumber = "999";
            _context.Participants.Update(savedP);
            _context.SaveChanges();

            Assert.That(_context.Participants.First().PhoneNumber, Is.EqualTo("999"));

            // DELETE
            _context.Participants.Remove(savedP);
            _context.SaveChanges();

            Assert.That(_context.Participants.Count(), Is.EqualTo(0));
        }
    }
}
