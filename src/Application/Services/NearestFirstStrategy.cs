using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

// Picks the closest candidate that can take the request.
public class NearestFirstStrategy : IAllocationStrategy
{
    public Shelter? PickShelter(AssistanceRequest request, IReadOnlyList<Shelter> candidates)
    {
        return candidates
            .Where(s => s.CanAccommodate(request.PeopleAffected))
            .OrderBy(s => GeoDistance.KmBetween(request.Latitude, request.Longitude, s.Latitude, s.Longitude))
            .FirstOrDefault();
    }

    public Resource? PickResource(AssistanceRequest request, IReadOnlyList<Resource> candidates)
    {
        // PeopleAffected is used as the quantity needed. Refine once units per category are defined.
        return candidates
            .Where(r => r.Category == request.AidNeeded && r.CanFulfill(request.PeopleAffected))
            .OrderBy(r => GeoDistance.KmBetween(request.Latitude, request.Longitude, r.Latitude, r.Longitude))
            .FirstOrDefault();
    }
}
