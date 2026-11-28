
using Domain.Entities;

namespace Application.Interfaces;

public interface IAiRecommendationRepository
{
    Task AddAsync(AiRecommendation recommendation);
    Task<AiRecommendation?> GetLatestForRequestAsync(Guid requestId);
    Task UpdateAsync(AiRecommendation recommendation);
    Task<bool> TryUpdatePendingReviewAsync(AiRecommendation recommendation);
}
