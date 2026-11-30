
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;

namespace Application.Services;

public class AssistanceRequestService
{
    private readonly IAssistanceRequestRepository _repository;
    private readonly NotificationService _notificationService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserRepository _users;

    public AssistanceRequestService(
        IAssistanceRequestRepository repository,
        NotificationService notificationService,
        IUnitOfWork unitOfWork,
        IUserRepository users)
    {
        _repository = repository;
        _notificationService = notificationService;
        _unitOfWork = unitOfWork;
        _users = users;
    }

    public async Task<AssistanceRequest> SubmitAsync(
        CreateAssistanceRequestDto dto,
        Guid userId)
    {
        await EnsureActiveCitizenAsync(userId);

        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ArgumentException("Title is required.");

        if (dto.Title.Trim().Length > 150)
            throw new ArgumentException("Title cannot exceed 150 characters.");

        if (dto.Description is null || dto.Description.Trim().Length > 2000)
            throw new ArgumentException("Description is required and cannot exceed 2000 characters.");

        if (dto.PeopleAffected < 1 || dto.PeopleAffected > 100000)
            throw new ArgumentException("People affected must be between 1 and 100000.");

        if (!double.IsFinite(dto.Latitude) || dto.Latitude < -90 || dto.Latitude > 90)
            throw new ArgumentException("Latitude must be between -90 and 90.");

        if (!double.IsFinite(dto.Longitude) || dto.Longitude < -180 || dto.Longitude > 180)
            throw new ArgumentException("Longitude must be between -180 and 180.");

        if (dto.CrisisEventID == Guid.Empty)
            throw new ArgumentException("A valid crisis event is required.");

        var request = new AssistanceRequest
        {
            Id = Guid.NewGuid(),
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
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

    public Task<AssistanceRequest?> ChangeStatusAsync(
        Guid id,
        RequestStatus next,
        Guid actorUserId)
    {
        return _unitOfWork.ExecuteInTransactionAsync<AssistanceRequest?>(async () =>
        {
            await EnsureAuthorizedStaffAsync(actorUserId);

            var request = await _repository.GetByIdAsync(id);

            if (request is null)
                return null;

            request.ChangeStatus(next);
            await _repository.UpdateAsync(request);

            await _notificationService.CreateAsync(
                new NotificationJob(
                    request.RequestedByUserId,
                    "Request Status Updated",
                    $"Your assistance request '{request.Title}' is now {request.Status}.",
                    $"request:{request.Id}:status:{request.Status}",
                    "RequestStatus"
                )
            );

            return request;
        });
    }

    public Task<List<AssistanceRequest>> GetByUserAsync(Guid userId)
    {
        return _repository.GetByUserAsync(userId);
    }

    public async Task<RequestListPageDto> GetStaffPageAsync(
        RequestStatus? status,
        UrgencyLevel? urgency,
        Guid? crisisEventId,
        ResourceCategory? aidNeeded,
        int page,
        int pageSize)
    {
        if (page < 1)
            throw new ArgumentException("Page must be at least 1.");

        if (pageSize < 1 || pageSize > 100)
            throw new ArgumentException("Page size must be between 1 and 100.");

        var (items, totalCount) = await _repository.GetPageAsync(
            status, urgency, crisisEventId, aidNeeded, page, pageSize);

        return new RequestListPageDto(
            page,
            pageSize,
            totalCount,
            (int)Math.Ceiling(totalCount / (double)pageSize),
            items.Select(r => AssistanceRequestResponseDto.From(
                r, r.RequestedByUser?.FullName ?? r.RequestedByUser?.Email)).ToList());
    }

    private async Task EnsureActiveCitizenAsync(Guid userId)
    {
        var user = await _users.GetByIdAsync(userId);

        if (user is null || !user.IsActive || user.Role != UserRole.Citizen)
            throw new UnauthorizedAccessException(
                "Only active citizens can submit assistance requests.");
    }

    private async Task EnsureAuthorizedStaffAsync(Guid userId)
    {
        var user = await _users.GetByIdAsync(userId);

        if (user is null ||
            !user.IsActive ||
            (user.Role != UserRole.Coordinator &&
             user.Role != UserRole.Admin))
        {
            throw new UnauthorizedAccessException(
                "Only active coordinators and administrators can change request statuses.");
        }
    }
}
