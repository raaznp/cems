using NUnit.Framework;
using CommunityEventSystem.Models;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;

namespace CommunityEventSystem.Tests.Validation
{
    [TestFixture]
    public class PersonValidationTests
    {
        private IList<ValidationResult> ValidateModel(object model)
        {
            var validationResults = new List<ValidationResult>();
            var ctx = new ValidationContext(model, null, null);
            Validator.TryValidateObject(model, ctx, validationResults, true);
            return validationResults;
        }

        [Test]
        public void Person_ShouldFails_WhenEmailIsInvalid()
        {
            // Arrange
            var person = new Participant
            {
                Name = "John Doe",
                Email = "invalid-email", // Bad format
                Password = "password123"
            };

            // Act
            var results = ValidateModel(person);

            // Assert
            Assert.That(results.Any(v => v.MemberNames.Contains("Email")), Is.True);
        }

        [Test]
        public void Person_ShouldPass_WhenAllFieldsValid()
        {
            // Arrange
            var person = new Participant
            {
                Name = "John Doe",
                Email = "john@example.com",
                PhoneNumber = "555-0123",
                Address = "123 Main St",
                Password = "securePassword"
            };

            // Act
            var results = ValidateModel(person);

            // Assert
            Assert.That(results, Is.Empty); // No validation errors
        }

        [Test]
        public void Person_ShouldFail_WhenNameIsMissing()
        {
             // Arrange
            var person = new Participant
            {
                Name = null!, // Required field
                Email = "john@example.com"
            };

            // Act
            var results = ValidateModel(person);

            // Assert
            Assert.That(results.Any(v => v.MemberNames.Contains("Name")), Is.True);
        }
    }
}
