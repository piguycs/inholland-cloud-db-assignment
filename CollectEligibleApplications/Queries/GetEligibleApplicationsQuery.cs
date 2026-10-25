using CollectEligibleApplications.Models;
using Mediator;

namespace CollectEligibleApplications.Queries;

public sealed record GetEligibleApplicationsQuery : IQuery<IEnumerable<MortgageApplicationResult>>;