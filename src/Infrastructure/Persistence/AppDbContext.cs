using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<CrisisEvent> CrisisEvents => Set<CrisisEvent>();
    public DbSet<AssistanceRequest> AssistanceRequests => Set<AssistanceRequest>();
    public DbSet<Shelter> Shelters => Set<Shelter>();
    public DbSet<Resource> Resources => Set<Resource>();
    public DbSet<Allocation> Allocations => Set<Allocation>();
    public DbSet<AiRecommendation> AiRecommendations => Set<AiRecommendation>();
    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Store enums as readable text ("Critical") instead of numbers (3)
        configurationBuilder.Properties<Enum>().HaveConversion<string>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Two accounts can't share an email
        modelBuilder.Entity<User>().Property(u => u.Email).HasMaxLength(256);
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

        // Each AI recommendation belongs to one request
        modelBuilder.Entity<AiRecommendation>()
            .HasOne<AssistanceRequest>()
            .WithMany()
            .HasForeignKey(a => a.AssistanceRequestId);

        // seed date for development and testing
        modelBuilder.Entity<User>().HasData(new User
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            FullName = "Test Citizen",
            Email = "citizen@test.local",
            // BCrypt hash of the dev-only password "Citizen123!". Replace before any shared environment.
            PasswordHash = "$2b$12$V3692I936tFM/cX1p9miBOmwiQm8Jp9lmirzRC11odtdFP3idAkfq",
            Role = UserRole.Citizen,
            IsActive = true,
            CreatedAt = new DateTime(2026, 11, 26, 0, 0, 0, DateTimeKind.Utc)
        });

        modelBuilder.Entity<CrisisEvent>().HasData(new CrisisEvent
        {
           Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
           Name = "Southern Province Floods",
           Description = "Seed Crisis used for testing.",
           Type = CrisisType.Flood,
           IsActive = true,
           StartedAt = new DateTime(2026, 11, 20, 0, 0, 0, DateTimeKind.Utc)
        });

        // Never delete child records automatically when a parent is deleted
        foreach (var fk in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            fk.DeleteBehavior = DeleteBehavior.Restrict;
    }
}