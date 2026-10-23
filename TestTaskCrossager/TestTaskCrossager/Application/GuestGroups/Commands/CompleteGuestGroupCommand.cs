using MediatR;
using TestTaskCrossager.Api.RequestsResponses;
using TestTaskCrossager.Errors;

namespace TestTaskCrossager.Application.GuestGroups.Commands
{
    public sealed record CompleteGuestGroupCommand(int GroupId) : IRequest<Result<CompleteVisitResponse>>;
}
