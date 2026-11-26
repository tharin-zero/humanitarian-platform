using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class AssistanceRequestService
{
    private readonly IAssistanceRequestRepository _repository;

    public AssistanceRequestService(IAssistanceRequestRepository reppository)
    {
        _repository = reppository;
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
            Description = dto.Descrioption,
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

    public Task<List<AssistanceRequest>> GetByUserAsync(Guid userId)
    {
        return _repository.GetByUserAsync(userId);
    }
}