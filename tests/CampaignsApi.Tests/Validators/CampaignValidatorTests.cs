using CampaignsApi.DTOs;
using CampaignsApi.Validators;
using Xunit;

namespace CampaignsApi.Tests.Validators;

public class CampaignValidatorTests
{
    private readonly CreateCampaignDtoValidator _validator;

    public CampaignValidatorTests()
    {
        _validator = new CreateCampaignDtoValidator();
    }

    [Fact]
    public void Should_Pass_For_Valid_Campaign()
    {
        // Arrange
        var campaign = new CreateCampaignDto
        {
            Name = "Test Campaign",
            Description = "Test Description",
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(30),
            Budget = 1000m,
            Status = "Draft"
        };

        // Act
        var result = _validator.Validate(campaign);

        // Assert
        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("   ")]
    public void Should_Fail_When_Name_Is_Invalid(string name)
    {
        // Arrange
        var campaign = new CreateCampaignDto
        {
            Name = name,
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(30),
            Budget = 1000m
        };

        // Act
        var result = _validator.Validate(campaign);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateCampaignDto.Name));
    }

    [Theory]
    [InlineData(-1000)]
    [InlineData(0)]
    public void Should_Fail_When_Budget_Is_Not_Positive(decimal budget)
    {
        // Arrange
        var campaign = new CreateCampaignDto
        {
            Name = "Test Campaign",
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(30),
            Budget = budget
        };

        // Act
        var result = _validator.Validate(campaign);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateCampaignDto.Budget));
    }

    [Fact]
    public void Should_Fail_When_EndDate_Before_StartDate()
    {
        // Arrange
        var campaign = new CreateCampaignDto
        {
            Name = "Test Campaign",
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(-1),
            Budget = 1000m
        };

        // Act
        var result = _validator.Validate(campaign);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateCampaignDto.EndDate));
    }

    [Theory]
    [InlineData("Invalid")]
    [InlineData("Random")]
    public void Should_Fail_When_Status_Is_Invalid(string status)
    {
        // Arrange
        var campaign = new CreateCampaignDto
        {
            Name = "Test Campaign",
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(30),
            Budget = 1000m,
            Status = status
        };

        // Act
        var result = _validator.Validate(campaign);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateCampaignDto.Status));
    }

    [Theory]
    [InlineData("Draft")]
    [InlineData("Active")]
    [InlineData("Completed")]
    [InlineData("Cancelled")]
    [InlineData(null)]  // null is valid as it defaults to "Draft"
    public void Should_Pass_When_Status_Is_Valid(string status)
    {
        // Arrange
        var campaign = new CreateCampaignDto
        {
            Name = "Test Campaign",
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(30),
            Budget = 1000m,
            Status = status
        };

        // Act
        var result = _validator.Validate(campaign);

        // Assert
        var statusErrors = result.Errors.Where(error => error.PropertyName == nameof(CreateCampaignDto.Status));
        Assert.Empty(statusErrors);
    }
}