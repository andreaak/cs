using MediatR;
using TestTaskCrossager.Application.Interfaces;
using TestTaskCrossager.Errors;
using TestTaskCrossager.Exceptions;

namespace TestTaskCrossager.Application.GuestGroups.Commands
{
    public sealed class LeaveGuestGroupHandler : IRequestHandler<LeaveGuestGroupCommand, Result>
    {
        private readonly IGuestGroupRepository _guestGroupRepository;
        private readonly ILogger<LeaveGuestGroupHandler> _logger;

        public LeaveGuestGroupHandler(
            IGuestGroupRepository guestGroupRepository,
            ILogger<LeaveGuestGroupHandler> logger)
        {
            _guestGroupRepository = guestGroupRepository;
            _logger = logger;
        }

        public async Task<Result> Handle(LeaveGuestGroupCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var updatedRows = await _guestGroupRepository.LeaveAsync(request.GroupId, cancellationToken);

                if (updatedRows == 1)
                {
                    return Result.Success();
                }

                var groupExists = await _guestGroupRepository.ExistsAsync(request.GroupId, cancellationToken);

                return groupExists
                    ? Result.Failure(ErrorCode.GroupInvalidStatus)
                    : Result.Failure(ErrorCode.GroupNotFound);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Failed to leave guest group {GroupId}.", request.GroupId);

                return Result.Failure(ErrorCode.ServerError);
            }
        }
    }
}
