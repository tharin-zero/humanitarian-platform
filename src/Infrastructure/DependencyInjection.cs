using Infrastructure.Outbox;

using Application.Interfaces;
using Application.Services;
using Infrastructure.AI;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IOutboxPublisher, OutboxPublisher>();

        services.AddScoped<IAssistanceRequestRepository, AssistanceRequestRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAiRecommendationRepository, AiRecommendationRepository>();
        services.AddScoped<IAuditRepository, AuditRepository>();
        services.AddScoped<IUrgencyClassifier, RuleBasedUrgencyClassifier>();
        services.AddScoped<IAllocationRepository, AllocationRepository>();
        services.AddScoped<IShelterRepository, ShelterRepository>();
        services.AddScoped<IResourceRepository, ResourceRepository>();
        services.AddScoped<IAllocationStrategy, NearestFirstStrategy>();
        services.AddScoped<INotificationRepository, NotificationRepository>();

        // Crisis event management.
        services.AddScoped<ICrisisEventRepository, CrisisEventRepository>();

        // Organisation management.
        services.AddScoped<IOrganisationRepository, OrganisationRepository>();
        services.AddScoped<IPhase3Repository, Phase3Repository>();
        services.AddScoped<IVolunteerRepository, VolunteerRepository>();
        services.AddScoped<IDonationRepository, DonationRepository>();
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
        services.AddScoped<ITokenService, JwtTokenService>();

        return services;
    }
}
