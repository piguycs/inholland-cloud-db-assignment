using Mediator;
using QueryMortgageApplication.Models;

namespace QueryMortgageApplication.Queries;

public sealed record GetMortgageApplicationResultQuery(Guid ResultId) : IQuery<MortgageApplicationResult?>;