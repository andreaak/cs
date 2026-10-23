using MediatR;
using TestTaskCrossager.Errors;

namespace TestTaskCrossager.Application.GuestGroups.Commands
{
    public sealed record LeaveGuestGroupCommand(int GroupId) : IRequest<Result>;
}
