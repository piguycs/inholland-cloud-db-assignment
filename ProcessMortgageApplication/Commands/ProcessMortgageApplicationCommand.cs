using Mediator;

namespace ProcessMortgageApplication.Commands;

public sealed record ProcessMortgageApplicationCommand(Guid ApplicationId) : ICommand;
