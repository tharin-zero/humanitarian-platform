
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
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Organisation> Organisations => Set<Organisation>();
    public DbSet<ShelterFacility> ShelterFacilities => Set<ShelterFacility>();
    public DbSet<ResourceMovement> ResourceMovements => Set<ResourceMovement>();
    public DbSet<Volunteer> Volunteers => Set<Volunteer>();
    public DbSet<VolunteerSkill> VolunteerSkills => Set<VolunteerSkill>();
    public DbSet<VolunteerAvailability> VolunteerAvailabilities => Set<VolunteerAvailability>();
    public DbSet<VolunteerAssignment> VolunteerAssignments => Set<VolunteerAssignment>();
    public DbSet<Donor> Donors => Set<Donor>();
    public DbSet<DonationCampaign> DonationCampaigns => Set<DonationCampaign>();
    public DbSet<Donation> Donations => Set<Donation>();
    public DbSet<DonationAllocation> DonationAllocations => Set<DonationAllocation>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<RequestEvidenceFile> RequestEvidenceFiles => Set<RequestEvidenceFile>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Store enums as readable text instead of numbers.
        configurationBuilder.Properties<Enum>().HaveConversion<string>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Two accounts cannot share an email.
        modelBuilder.Entity<User>()
            .Property(u => u.Email)
            .HasMaxLength(256);

        modelBuilder.Entity<User>()
            .Property(u => u.PhoneNumber)
            .HasMaxLength(30);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Each AI recommendation belongs to one request.
        modelBuilder.Entity<AiRecommendation>()
            .HasOne<AssistanceRequest>()
            .WithMany()
            .HasForeignKey(a => a.AssistanceRequestId);

        // Development seed user.
        modelBuilder.Entity<User>().HasData(new User
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            FullName = "Test Citizen",
            Email = "citizen@test.local",
            PasswordHash = "$2b$12$V3692I936tFM/cX1p9miBOmwiQm8Jp9lmirzRC11odtdFP3idAkfq",
            Role = UserRole.Citizen,
            IsActive = true,
            EmailNotificationsEnabled = true,
            SmsNotificationsEnabled = false,
            CreatedAt = new DateTime(2026, 11, 26, 0, 0, 0, DateTimeKind.Utc)
        });

        // Development seed crisis.
        modelBuilder.Entity<CrisisEvent>().HasData(new CrisisEvent
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Name = "Southern Province Floods",
            Description = "Seed Crisis used for testing.",
            Type = CrisisType.Flood,
            IsActive = true,
            StartedAt = new DateTime(2026, 11, 20, 0, 0, 0, DateTimeKind.Utc)
        });

        modelBuilder.Entity<ShelterFacility>()
            .Property(f => f.Name).HasMaxLength(80);

        modelBuilder.Entity<ShelterFacility>()
            .HasOne<Shelter>().WithMany(s => s.Facilities)
            .HasForeignKey(f => f.ShelterId).OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Shelter>()
            .Property(s => s.Name).HasMaxLength(150);

        modelBuilder.Entity<Shelter>()
            .Property(s => s.Address).HasMaxLength(500);

        modelBuilder.Entity<Resource>()
            .Property(r => r.Name).HasMaxLength(150);

        modelBuilder.Entity<Resource>()
            .Property(r => r.StorageLocation).HasMaxLength(500);

        modelBuilder.Entity<ResourceMovement>()
            .Property(m => m.Reason).HasMaxLength(300);

        modelBuilder.Entity<ResourceMovement>()
            .HasOne<Resource>().WithMany().HasForeignKey(m => m.ResourceId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ResourceMovement>()
            .HasIndex(m => new { m.ResourceId, m.OccurredAt });

        // Volunteer management relationships and constraints.
        modelBuilder.Entity<Volunteer>().HasIndex(v => v.UserId).IsUnique();

        modelBuilder.Entity<Volunteer>()
            .HasOne(v => v.User).WithMany()
            .HasForeignKey(v => v.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Volunteer>()
            .HasOne(v => v.Organisation).WithMany()
            .HasForeignKey(v => v.OrganisationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<VolunteerSkill>()
            .Property(s => s.Name).HasMaxLength(80);

        modelBuilder.Entity<VolunteerSkill>()
            .HasOne<Volunteer>().WithMany(v => v.Skills)
            .HasForeignKey(s => s.VolunteerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<VolunteerAvailability>()
            .HasOne<Volunteer>().WithMany(v => v.Availability)
            .HasForeignKey(a => a.VolunteerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<VolunteerAssignment>()
            .Property(a => a.Title).HasMaxLength(150);

        modelBuilder.Entity<VolunteerAssignment>()
            .Property(a => a.OperationalArea).HasMaxLength(150);

        modelBuilder.Entity<VolunteerAssignment>()
            .HasOne(a => a.Volunteer).WithMany(v => v.Assignments)
            .HasForeignKey(a => a.VolunteerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<VolunteerAssignment>()
            .HasOne(a => a.CrisisEvent).WithMany()
            .HasForeignKey(a => a.CrisisEventId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<VolunteerAssignment>()
            .HasIndex(a => new { a.VolunteerId, a.StartsAt, a.EndsAt });

        // Donation management relationships and indexes.
        modelBuilder.Entity<Donor>()
            .Property(x => x.Name).HasMaxLength(150);

        modelBuilder.Entity<Donor>()
            .Property(x => x.Email).HasMaxLength(256);

        modelBuilder.Entity<Donor>()
            .HasIndex(x => x.UserId)
            .IsUnique()
            .HasFilter("[UserId] IS NOT NULL");

        modelBuilder.Entity<DonationCampaign>()
            .Property(x => x.Name).HasMaxLength(150);

        modelBuilder.Entity<DonationCampaign>()
            .Property(x => x.Currency).HasMaxLength(3);

        modelBuilder.Entity<DonationCampaign>()
            .Property(x => x.MonetaryTarget).HasPrecision(18, 2);

        modelBuilder.Entity<Donation>()
            .Property(x => x.Currency).HasMaxLength(3);

        modelBuilder.Entity<Donation>()
            .Property(x => x.MaterialName).HasMaxLength(150);

        modelBuilder.Entity<Donation>()
            .Property(x => x.Amount).HasPrecision(18, 2);

        modelBuilder.Entity<Donation>()
            .Property(x => x.Quantity).HasPrecision(18, 3);

        // Explicitly connect the existing navigation properties.
        modelBuilder.Entity<Donation>()
            .HasOne(x => x.Donor).WithMany()
            .HasForeignKey(x => x.DonorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Donation>()
            .HasOne<DonationCampaign>().WithMany()
            .HasForeignKey(x => x.CampaignId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Donation>()
            .HasOne<CrisisEvent>().WithMany()
            .HasForeignKey(x => x.CrisisEventId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DonationAllocation>()
            .Property(x => x.Amount).HasPrecision(18, 2);

        modelBuilder.Entity<DonationAllocation>()
            .Property(x => x.Quantity).HasPrecision(18, 3);

        modelBuilder.Entity<DonationAllocation>()
            .HasOne(x => x.Donation).WithMany(x => x.Allocations)
            .HasForeignKey(x => x.DonationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DonationAllocation>()
            .HasOne<CrisisEvent>().WithMany()
            .HasForeignKey(x => x.CrisisEventId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DonationAllocation>()
            .HasOne<Shelter>().WithMany()
            .HasForeignKey(x => x.ShelterId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Donation>()
            .HasIndex(x => new { x.DonorId, x.CreatedAt });

        modelBuilder.Entity<Donation>()
            .HasIndex(x => new { x.CampaignId, x.Status });

        // Secure evidence upload metadata. File bytes are stored outside wwwroot.
        modelBuilder.Entity<RequestEvidenceFile>()
            .Property(x => x.OriginalFileName).HasMaxLength(255);

        modelBuilder.Entity<RequestEvidenceFile>()
            .Property(x => x.StoredFileName).HasMaxLength(100);

        modelBuilder.Entity<RequestEvidenceFile>()
            .Property(x => x.ContentType).HasMaxLength(100);

        modelBuilder.Entity<RequestEvidenceFile>()
            .HasOne<AssistanceRequest>().WithMany()
            .HasForeignKey(x => x.AssistanceRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RequestEvidenceFile>()
            .HasIndex(x => new { x.AssistanceRequestId, x.UploadedAt });

        // Durable outbox.
        modelBuilder.Entity<OutboxMessage>()
            .Property(x => x.EventType).HasMaxLength(150);

        modelBuilder.Entity<OutboxMessage>()
            .Property(x => x.Status).HasMaxLength(20);

        modelBuilder.Entity<OutboxMessage>()
            .Property(x => x.LastError).HasMaxLength(2000);

        modelBuilder.Entity<OutboxMessage>()
            .Property(x => x.DeduplicationKey).HasMaxLength(200);

        modelBuilder.Entity<OutboxMessage>()
            .HasIndex(x => new { x.EventType, x.DeduplicationKey })
            .IsUnique()
            .HasFilter("[DeduplicationKey] IS NOT NULL");

        modelBuilder.Entity<OutboxMessage>()
            .HasIndex(x => new { x.Status, x.NextAttemptAt, x.OccurredAt });

        // Organisation constraints.
        modelBuilder.Entity<Organisation>()
            .Property(o => o.Name).HasMaxLength(150);

        modelBuilder.Entity<Organisation>()
            .Property(o => o.RegistrationNumber).HasMaxLength(100);

        modelBuilder.Entity<Organisation>()
            .HasIndex(o => o.RegistrationNumber)
            .IsUnique()
            .HasFilter("[RegistrationNumber] IS NOT NULL");

        // Notification constraints.
        modelBuilder.Entity<Notification>()
            .Property(n => n.Title).HasMaxLength(150);

        modelBuilder.Entity<Notification>()
            .Property(n => n.Message).HasMaxLength(1000);

        modelBuilder.Entity<Notification>()
            .Property(n => n.DeduplicationKey).HasMaxLength(200);

        modelBuilder.Entity<Notification>()
            .HasIndex(n => new { n.UserId, n.DeduplicationKey })
            .IsUnique();

        modelBuilder.Entity<Notification>()
            .HasOne<User>().WithMany()
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Allocation rows must always represent exactly one positive-quantity target.
        modelBuilder.Entity<Allocation>()
            .ToTable("Allocations", table =>
            {
                table.HasCheckConstraint(
                    "CK_Allocations_ExactlyOneTarget",
                    "([ShelterId] IS NOT NULL AND [ResourceId] IS NULL) OR ([ShelterId] IS NULL AND [ResourceId] IS NOT NULL)");

                table.HasCheckConstraint(
                    "CK_Allocations_PositiveQuantity",
                    "[Quantity] > 0");
            });

        // A request can have only one shelter allocation.
        modelBuilder.Entity<Allocation>()
            .HasIndex(
                a => a.AssistanceRequestId,
                "IX_Allocations_AssistanceRequestId_Shelter")
            .IsUnique()
            .HasFilter("[ShelterId] IS NOT NULL");

        // A request can have only one resource allocation.
        modelBuilder.Entity<Allocation>()
            .HasIndex(
                a => a.AssistanceRequestId,
                "IX_Allocations_AssistanceRequestId_Resource")
            .IsUnique()
            .HasFilter("[ResourceId] IS NOT NULL");

        // Never delete child records automatically when a parent is deleted.
        foreach (var fk in modelBuilder.Model.GetEntityTypes()
                     .SelectMany(e => e.GetForeignKeys()))
        {
            fk.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}
