using Domain.Entities;
using Domain.Enums;

namespace Domain.Entities;

public class CrisisEvent
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public CrisisType Type { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime StartedAt { get; set; }

    //one crysis has many reqs

    public ICollection<AssistanceRequest> Requests { get; set; } = new List<AssistanceRequest>();
}