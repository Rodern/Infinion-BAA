using System;

namespace CampaignsApi.DTOs
{
    public record BatchCreateResponse(int SuccessCount, int FailureCount, IEnumerable<string> Errors);
    
    public record CampaignDto(Guid Id, string Name, string? Description, DateTime StartDate, DateTime EndDate, decimal Budget, string Status, string CreatedBy, DateTime CreatedAt, DateTime? UpdatedAt);

    public class CreateCampaignDto
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Budget { get; set; }
        public string? Status { get; set; }
    }

    public class UpdateCampaignDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal? Budget { get; set; }
        public string? Status { get; set; }
    }
}
