using NUnit.Framework;
using CommunityEventSystem.Services;
using CommunityEventSystem.Models;
using System;
using System.Collections.Generic;

namespace CommunityEventSystem.Tests.Services
{
    [TestFixture]
    public class EventAlgorithmsTests
    {
        [Test]
        public void SortEventsByDate_ShouldSortAscending_WhenDefault()
        {
            // Arrange
            var events = new List<Event>
            {
                new Event { Title = "Future", StartDate = DateTime.Now.AddDays(10) },
                new Event { Title = "Past", StartDate = DateTime.Now.AddDays(-10) },
                new Event { Title = "Now", StartDate = DateTime.Now }
            };

            // Act
            var sorted = EventAlgorithms.SortEventsByDate(events);

            // Assert
            Assert.That(sorted[0].Title, Is.EqualTo("Past"));
            Assert.That(sorted[1].Title, Is.EqualTo("Now"));
            Assert.That(sorted[2].Title, Is.EqualTo("Future"));
        }

        [Test]
        public void SortEventsByDate_ShouldSortDescending_WhenSpecified()
        {
            // Arrange
            var events = new List<Event>
            {
                new Event { Title = "Future", StartDate = DateTime.Now.AddDays(10) },
                new Event { Title = "Past", StartDate = DateTime.Now.AddDays(-10) },
                new Event { Title = "Now", StartDate = DateTime.Now }
            };

            // Act
            var sorted = EventAlgorithms.SortEventsByDate(events, descending: true);

            // Assert
            Assert.That(sorted[0].Title, Is.EqualTo("Future"));
            Assert.That(sorted[1].Title, Is.EqualTo("Now"));
            Assert.That(sorted[2].Title, Is.EqualTo("Past"));
        }

        [Test]
        public void SearchEvents_ShouldPrioritizeTitleMatch()
        {
            // Arrange
            var allVenues = new List<Venue>();
            var events = new List<Event>
            {
                new Event { Title = "Tech Conference", Category = "Other", Description = "A generic event", VenueIds = new() },
                new Event { Title = "Other Event", Category = "Tech", Description = "Tech details", VenueIds = new() }
            };

            // Act
            var results = EventAlgorithms.SearchEvents(events, "Tech", allVenues);

            // Assert
            // "Tech Conference" matches title (10pts) > "Other Event" matches category (8pts)
            Assert.That(results[0].Title, Is.EqualTo("Tech Conference"));
        }

        [Test]
        public void SearchEvents_ShouldBeCaseInsensitive()
        {
             // Arrange
            var allVenues = new List<Venue>();
            var events = new List<Event>
            {
                new Event { Title = "Music Fest", Category = "Music", Description = "Fun", VenueIds = new() }
            };

            // Act
            var results = EventAlgorithms.SearchEvents(events, "music", allVenues);

            // Assert
            Assert.That(results.Count, Is.EqualTo(1));
            Assert.That(results[0].Title, Is.EqualTo("Music Fest"));
        }
    }
}
