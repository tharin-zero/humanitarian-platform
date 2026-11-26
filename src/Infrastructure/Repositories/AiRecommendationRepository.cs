using Application.Interfaces;
using Domain.Entities;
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
}
