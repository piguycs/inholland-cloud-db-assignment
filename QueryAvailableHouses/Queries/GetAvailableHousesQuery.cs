using Mediator;
using QueryAvailableHouses.Models;

namespace QueryAvailableHouses.Queries;

public sealed record GetAvailableHousesQuery : IQuery<IEnumerable<House>>;