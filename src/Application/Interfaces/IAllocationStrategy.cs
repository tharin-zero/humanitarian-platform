using Domain.Entities;

namespace Application.Interfaces;

// Chooses where a request's people or aid should go. Swap implementations to change the policy.
public interface IAllocationStrategy
{
    Shelter? PickShelter(AssistanceRequest request, IReadOnlyList<Shelter> candidates);
    Resource? PickResource(AssistanceRequest request, IReadOnlyList<Resource> candidates);
}
