using GiveAID.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GiveAID.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Cause> Causes => Set<Cause>();
    public DbSet<Donation> Donations => Set<Donation>();
    public DbSet<NGO> NGOs => Set<NGO>();
    public DbSet<Partner> Partners => Set<Partner>();
    public DbSet<Programme> Programmes => Set<Programme>();
    public DbSet<ProgrammeInterest> ProgrammeInterests => Set<ProgrammeInterest>();
    public DbSet<GalleryImage> GalleryImages => Set<GalleryImage>();
    public DbSet<Query> Queries => Set<Query>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Donation>()
            .Property(d => d.Amount)
            .HasPrecision(18, 2);

        builder.Entity<Cause>()
            .Property(c => c.GoalAmount)
            .HasPrecision(18, 2);

        builder.Entity<Cause>()
            .Property(c => c.RaisedAmount)
            .HasPrecision(18, 2);

        // Seed default causes
        builder.Entity<Cause>().HasData(
            new Cause { Id = 1, Name = "Children", Slug = "children", Description = "Support for underprivileged and specially challenged children.", Icon = "🧒", GoalAmount = 500000, RaisedAmount = 340000 },
            new Cause { Id = 2, Name = "Education", Slug = "education", Description = "Books, schools and scholarships for those who need it most.", Icon = "🎓", GoalAmount = 600000, RaisedAmount = 486000 },
            new Cause { Id = 3, Name = "Health", Slug = "health", Description = "Free medical camps and healthcare for rural communities.", Icon = "🏥", GoalAmount = 700000, RaisedAmount = 518000 },
            new Cause { Id = 4, Name = "Women", Slug = "women", Description = "Empowerment programs for women in underserved communities.", Icon = "👩", GoalAmount = 400000, RaisedAmount = 220000 },
            new Cause { Id = 5, Name = "Environment", Slug = "environment", Description = "Tree planting, clean water and sustainability projects.", Icon = "🌱", GoalAmount = 300000, RaisedAmount = 126000 },
            new Cause { Id = 6, Name = "Elderly", Slug = "elderly", Description = "Care homes, meals and companionship for the elderly.", Icon = "👴", GoalAmount = 250000, RaisedAmount = 95000 },
            new Cause { Id = 7, Name = "Youth", Slug = "youth", Description = "Skills and sports development for underprivileged youth.", Icon = "🧑", GoalAmount = 350000, RaisedAmount = 175000 },
            new Cause { Id = 8, Name = "Differently Abled", Slug = "disabled", Description = "Support and therapy for people with disabilities.", Icon = "♿", GoalAmount = 300000, RaisedAmount = 132000 },
            new Cause { Id = 9, Name = "Emergency Relief", Slug = "emergency", Description = "Rapid response aid for disaster-affected communities.", Icon = "🆘", GoalAmount = 1000000, RaisedAmount = 620000 }
        );
    }
}
