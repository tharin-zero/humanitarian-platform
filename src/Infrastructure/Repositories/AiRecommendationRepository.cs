
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class AiRecommendationRepository : IAiRecommendationRepository
{
    private readonly AppDbContext _context;

    public AiRecommendationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(AiRecommendation recommendation)
    {
        _context.AiRecommendations.Add(recommendation);
        await _context.SaveChangesAsync();
    }

    public async Task<AiRecommendation?> GetLatestForRequestAsync(Guid requestId)
    {
        return await _context.AiRecommendations
            .Where(r => r.AssistanceRequestId == requestId)
            .OrderByDescending(r => r.CreatedAt)
            .FirstOrDefaultAsync();
    }

    public async Task UpdateAsync(AiRecommendation recommendation)
    {
        _context.AiRecommendations.Update(recommendation);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> TryUpdatePendingReviewAsync(
        AiRecommendation recommendation)
    {
        var affected = await _context.AiRecommendations
            .Where(r => r.Id == recommendation.Id
                && r.Decision == HumanDecision.Pending)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(r => r.Decision, recommendation.Decision)
                .SetProperty(r => r.FinalUrgency, recommendation.FinalUrgency)
                .SetProperty(r => r.ReviewedByUserId, recommendation.ReviewedByUserId)
                .SetProperty(r => r.ReviewReason, recommendation.ReviewReason)
                .SetProperty(r => r.ReviewedAt, recommendation.ReviewedAt));

        // ExecuteUpdateAsync bypasses EF's change tracker.
        // Detach the tracked entity to prevent a later SaveChangesAsync
        // from overwriting the conditional database update.
        _context.Entry(recommendation).State = EntityState.Detached;

        return affected == 1;
    }
}
