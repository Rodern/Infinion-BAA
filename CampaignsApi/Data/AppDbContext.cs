using CampaignsApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CampaignsApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Campaign> Campaigns { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Soft-delete global filter
            modelBuilder.Entity<Campaign>().HasQueryFilter(c => !c.IsDeleted);

            modelBuilder.Entity<Campaign>().Property(c => c.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        }
    }
}
