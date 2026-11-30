using Domain.Entities;
using Domain.Enums;

namespace Application.Interfaces;

public interface IAssistanceRequestRepository
{
    Task AddAsync(AssistanceRequest request);
    Task<AssistanceRequest?> GetByIdAsync(Guid id);
    Task<List<AssistanceRequest>> GetByUserAsync(Guid userId);
    Task<List<AssistanceRequest>> GetByCrisisAsync(Guid crisisEventID);
    Task<(List<AssistanceRequest> Items, int TotalCount)> GetPageAsync(
        RequestStatus? status,
        UrgencyLevel? urgency,
        Guid? crisisEventId,
        ResourceCategory? aidNeeded,
        int page,
        int pageSize);
    Task UpdateAsync(AssistanceRequest request);
}