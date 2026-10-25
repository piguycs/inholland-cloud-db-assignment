using Mediator;
using SubmitMortgageApplication.Dto;

namespace SubmitMortgageApplication.Commands;

public sealed record SubmitMortgageApplicationCommand(MortgageApplicationReq Request) : ICommand<Guid>;
