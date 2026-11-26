using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public class AssistanceRequestService
{
    private readonly IAssistanceRequestRepository _repository;

    public AssistanceRequestService(IAssistanceRequestRepository repository)
    {
        _repository = repository;
    }

    public async Task<AssistanceRequest> SubmitAsync(CreateAssistanceRequestDto dto, Guid userId)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ArgumentException("Title is required.");

        if (dto.PeopleAffected < 1)
            throw new ArgumentException("At least one person must be affected.");

        var request = new AssistanceRequest
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Description = dto.Description,
            AidNeeded = dto.AidNeeded,
            PeopleAffected = dto.PeopleAffected,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            CrisisEventId = dto.CrisisEventID,
            RequestedByUserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(request);
        return request;
    }

    public Task<AssistanceRequest?> GetByIdAsync(Guid id)
    {
        return _repository.GetByIdAsync(id);
    }

    public async Task<AssistanceRequest?> ChangeStatusAsync(Guid id, RequestStatus next)
    {
        var request = await _repository.GetByIdAsync(id);
        if (request is null)
            return null;

        // Throws InvalidOperationException if the transition is not allowed.
        request.ChangeStatus(next);
        await _repository.UpdateAsync(request);
        return request;
    }

    public Task<List<AssistanceRequest>> GetByUserAsync(Guid userId)
    {
        return _repository.GetByUserAsync(userId);
    }
}