using Domain.Entities;

namespace Application.Interfaces;

public interface IAssistanceRequestRepository
{
    Task AddAsync(AssistanceRequest request);
    Task<AssistanceRequest?> GetByIdAsync(Guid id);
    Task<List<AssistanceRequest>> GetByUserAsync(Guid userId);
    Task<List<AssistanceRequest>> GetByCrisisAsync(Guid crisisEventID);
    Task UpdateAsync(AssistanceRequest request);
}