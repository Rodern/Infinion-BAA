using CampaignsApi.Data;
using CampaignsApi.DTOs;
using CampaignsApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampaignsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CampaignsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly ILogger<CampaignsController> _logger;

        public CampaignsController(AppDbContext db, ILogger<CampaignsController> logger)
        {
            _db = db;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CampaignDto>>> Get([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? name = null, [FromQuery] string? status = null, [FromQuery] string? sortBy = "CreatedAt", [FromQuery] string? sortDir = "desc")
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0 || pageSize > 100) pageSize = 20;

            var query = _db.Campaigns.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name)) query = query.Where(c => c.Name.Contains(name));
            if (!string.IsNullOrWhiteSpace(status)) query = query.Where(c => c.Status == status);

            // Sorting (basic)
            query = (sortBy?.ToLowerInvariant(), sortDir?.ToLowerInvariant()) switch
            {
                ("name", "asc") => query.OrderBy(c => c.Name),
                ("name", "desc") => query.OrderByDescending(c => c.Name),
                ("startdate", "asc") => query.OrderBy(c => c.StartDate),
                ("startdate", "desc") => query.OrderByDescending(c => c.StartDate),
                ("enddate", "asc") => query.OrderBy(c => c.EndDate),
                ("enddate", "desc") => query.OrderByDescending(c => c.EndDate),
                ("budget", "asc") => query.OrderBy(c => c.Budget),
                ("budget", "desc") => query.OrderByDescending(c => c.Budget),
                (_, "asc") => query.OrderBy(c => c.CreatedAt),
                _ => query.OrderByDescending(c => c.CreatedAt),
            };

            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            var dto = items.Select(c => new CampaignDto(c.Id, c.Name, c.Description, c.StartDate, c.EndDate, c.Budget, c.Status, c.CreatedBy, c.CreatedAt, c.UpdatedAt));

            return Ok(dto);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CampaignDto>> GetById(Guid id)
        {
            var c = await _db.Campaigns.FindAsync(id);
            if (c == null) return NotFound();
            return Ok(new CampaignDto(c.Id, c.Name, c.Description, c.StartDate, c.EndDate, c.Budget, c.Status, c.CreatedBy, c.CreatedAt, c.UpdatedAt));
        }

        [HttpPost]
        public async Task<ActionResult<CampaignDto>> Create([FromBody] CreateCampaignDto input)
        {
            var campaign = new Campaign
            {
                Id = Guid.NewGuid(),
                Name = input.Name,
                Description = input.Description,
                StartDate = input.StartDate,
                EndDate = input.EndDate,
                Budget = input.Budget,
                Status = input.Status ?? "Draft",
                CreatedAt = DateTime.UtcNow,
                CreatedBy = User?.Identity?.Name ?? "system"
            };

            _db.Campaigns.Add(campaign);
            await _db.SaveChangesAsync();

            var dto = new CampaignDto(campaign.Id, campaign.Name, campaign.Description, campaign.StartDate, campaign.EndDate, campaign.Budget, campaign.Status, campaign.CreatedBy, campaign.CreatedAt, campaign.UpdatedAt);

            return CreatedAtAction(nameof(GetById), new { id = campaign.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, [FromBody] UpdateCampaignDto input)
        {
            var campaign = await _db.Campaigns.FindAsync(id);
            if (campaign == null) return NotFound();

            if (input.Name != null) campaign.Name = input.Name;
            if (input.Description != null) campaign.Description = input.Description;
            if (input.StartDate.HasValue) campaign.StartDate = input.StartDate.Value;
            if (input.EndDate.HasValue) campaign.EndDate = input.EndDate.Value;
            if (input.Budget.HasValue) campaign.Budget = input.Budget.Value;
            if (input.Status != null) campaign.Status = input.Status;

            campaign.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var campaign = await _db.Campaigns.FindAsync(id);
            if (campaign == null) return NotFound();

            // Soft delete
            campaign.IsDeleted = true;
            campaign.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost("batch")]
        public async Task<ActionResult<BatchCreateResponse>> BatchCreate([FromBody] IEnumerable<CreateCampaignDto> campaigns)
        {
            if (campaigns == null) return BadRequest("No campaigns provided");

            var errors = new List<string>();
            var successCount = 0;
            var now = DateTime.UtcNow;
            var creator = User?.Identity?.Name ?? "system";

            foreach (var input in campaigns)
            {
                try
                {
                    var campaign = new Campaign
                    {
                        Id = Guid.NewGuid(),
                        Name = input.Name,
                        Description = input.Description,
                        StartDate = input.StartDate,
                        EndDate = input.EndDate,
                        Budget = input.Budget,
                        Status = input.Status ?? "Draft",
                        CreatedAt = now,
                        CreatedBy = creator
                    };

                    _db.Campaigns.Add(campaign);
                    successCount++;
                }
                catch (Exception ex)
                {
                    errors.Add($"Failed to create campaign '{input.Name}': {ex.Message}");
                    _logger.LogError(ex, "Failed to create campaign in batch operation");
                }
            }

            try
            {
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                errors.Add($"Failed to save changes to database: {ex.Message}");
                _logger.LogError(ex, "Failed to save batch campaign creation changes");
                return StatusCode(500, new BatchCreateResponse(0, campaigns.Count(), errors));
            }

            var response = new BatchCreateResponse(successCount, campaigns.Count() - successCount, errors);
            return Ok(response);
        }
    }
}
