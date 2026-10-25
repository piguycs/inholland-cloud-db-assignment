using EmailSender.Models;
using Mediator;

namespace EmailSender.Queries;

public sealed record GetNotificationResultQuery(Guid ResultId) : IQuery<MortgageApplicationResult?>;