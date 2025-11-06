using CampaignsApi.DTOs;
using CampaignsApi.Validators;
using Xunit;
using FluentValidation.Results;
using System.Linq;
using Xunit;

namespace CampaignsApi.Tests
{
    public class ValidatorTests
    {
        [Fact]
        public void CreateCampaignDtoValidator_Should_Have_Errors_For_Invalid_Data()
        {
            var validator = new CreateCampaignDtoValidator();

            var dto = new CreateCampaignDto
            {
                Name = "",
                StartDate = DateTime.UtcNow.AddDays(10),
                EndDate = DateTime.UtcNow,
                Budget = -5
            };

            ValidationResult result = validator.Validate(dto);
            Assert.False(result.IsValid);
            var messages = result.Errors.Select(e => e.PropertyName).ToList();
            Assert.Contains("Name", messages);
            Assert.Contains("StartDate", messages);
            Assert.Contains("Budget", messages);
        }
    }
}
