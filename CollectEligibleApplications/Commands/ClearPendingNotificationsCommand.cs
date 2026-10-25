using Mediator;

namespace CollectEligibleApplications.Commands;

public sealed record ClearPendingNotificationsCommand(Guid[] ResultIds) : ICommand;
