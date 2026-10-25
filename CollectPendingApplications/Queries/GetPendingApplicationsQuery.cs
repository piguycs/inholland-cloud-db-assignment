using CollectPendingApplications.Models;
using Mediator;

namespace CollectPendingApplications.Queries;

public sealed record GetPendingApplicationsQuery : IQuery<IEnumerable<MortgageApplication>>;