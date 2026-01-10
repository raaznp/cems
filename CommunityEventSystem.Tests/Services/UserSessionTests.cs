using NUnit.Framework;
using CommunityEventSystem.Services;
using CommunityEventSystem.Models;
using System.Collections.Generic;

namespace CommunityEventSystem.Tests.Services
{
    [TestFixture]
    public class UserSessionTests
    {
        private UserSession _session;

        [SetUp]
        public void Setup()
        {
            _session = new UserSession();
        }

        [Test]
        public void Login_ShouldSetCurrentPerson_AndNotifyChange()
        {
            // Arrange
            var user = new Participant { Name = "Test", Email = "test@test.com", Password = "pw" };
            bool eventFired = false;
            _session.OnChange += () => eventFired = true;

            // Act
            _session.Login(user);

            // Assert
            Assert.That(_session.IsLoggedIn, Is.True);
            Assert.That(_session.CurrentPerson, Is.EqualTo(user));
            Assert.That(eventFired, Is.True);
        }

        [Test]
        public void Logout_ShouldClearPerson_AndNotifyChange()
        {
            // Arrange
            var user = new Participant { Name = "Test", Email = "test@test.com", Password = "pw" };
            _session.Login(user);
            bool eventFired = false;
            _session.OnChange += () => eventFired = true;

            // Act
            _session.Logout();

            // Assert
            Assert.That(_session.IsLoggedIn, Is.False);
            Assert.That(_session.CurrentPerson, Is.Null);
            Assert.That(eventFired, Is.True);
        }

        [Test]
        public void IsAdmin_ShouldReturnTrue_OnlyForAdminUser()
        {
            // Arrange
            var admin = new Admin { Name = "Admin", Email = "admin@test.com", Password = "pw", Department = "IT" };
            var participant = new Participant { Name = "User", Email = "user@test.com", Password = "pw" };

            // Act & Assert
            
            // Case 1: Participant
            _session.Login(participant);
            Assert.That(_session.IsAdmin, Is.False);

            // Case 2: Admin
            _session.Login(admin);
            Assert.That(_session.IsAdmin, Is.True);
        }
    }
}
