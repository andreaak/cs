using MediatR;
using Microsoft.Data.SqlClient;
using System.Data;
using TestTaskCrossager.Api.RequestsResponses;
using TestTaskCrossager.Application.Interfaces;
using TestTaskCrossager.Entities;
using TestTaskCrossager.Errors;
using TestTaskCrossager.Exceptions;
using TestTaskCrossager.Helpers;
using TestTaskCrossager.Services;
using static TestTaskCrossager.Api.Mappers.GuestGroupMapper;


namespace TestTaskCrossager.Application.GuestGroups.Commands
{

    public sealed class CompleteGuestGroupHandler : IRequestHandler<CompleteGuestGroupCommand, Result<CompleteVisitResponse>>
    {
        private readonly IGuestGroupRepository _guestGroupRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly SeatingService _seatingService;
        private readonly ILogger<CompleteGuestGroupHandler> _logger;

        public CompleteGuestGroupHandler(IGuestGroupRepository guestGroupRepository, IUnitOfWork unitOfWork, SeatingService seatingService, ILogger<CompleteGuestGroupHandler> logger)
        {
            _guestGroupRepository = guestGroupRepository;
            _unitOfWork = unitOfWork;
            _seatingService = seatingService;
            _logger = logger;
        }

        public async Task<Result<CompleteVisitResponse>> Handle(CompleteGuestGroupCommand request, CancellationToken cancellationToken)
        {
            var retryPipeline = _unitOfWork.CreateDeadlockRetryPipeline<CompleteVisitResponse>();

            try
            {
                return await retryPipeline.ExecuteAsync(async token => await _unitOfWork.ExecuteInTransactionAsync(IsolationLevel.Serializable, async transactionToken =>
                    {
                        var group = await _guestGroupRepository.GetSeatedGroupWithTableAsync(request.GroupId, transactionToken);

                        if (group is null)
                        {
                            return Result<CompleteVisitResponse>.Failure(ErrorCode.GroupNotFound);
                        }

                        if (group.Status != GuestGroupStatus.Seated)
                        {
                            return Result<CompleteVisitResponse>.Failure(ErrorCode.GroupInvalidStatus);
                        }

                        if (group.Table is null)
                        {
                            _logger.LogError("Seated group {GroupId} has no table.", request.GroupId);
                            return Result<CompleteVisitResponse>.Failure(ErrorCode.ServerError);
                        }

                        group.Status = GuestGroupStatus.Completed;

                        var occupiedPlaces = group.Table.GuestGroups
                            .Where(otherGroup => otherGroup.Id != group.Id && otherGroup.Status == GuestGroupStatus.Seated)
                            .Sum(otherGroup => otherGroup.Size);

                        var freePlaces = group.Table.Capacity - occupiedPlaces;

                        var waitingGroups = await _guestGroupRepository.GetWaitingGroupsAsync(freePlaces, transactionToken);

                        var newlySeatedGroups = _seatingService.SelectGroupsForTable(waitingGroups, group.Table, freePlaces);

                        await _unitOfWork.SaveChangesAsync(transactionToken);

                        var response = new CompleteVisitResponse(newlySeatedGroups.Select(MapToNewlySeatedGroup).ToArray());

                        return Result<CompleteVisitResponse>.Success(response);

                    }, token), cancellationToken);
            }
            catch (SqlException exception) when (exception.Number == 1205)
            {
                _logger.LogError(exception, "Failed to complete visit for group {GroupId} after all deadlock retry attempts.", request.GroupId);

                return Result<CompleteVisitResponse>.Failure(ErrorCode.ServerError);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Failed to complete visit for group {GroupId}.", request.GroupId);
                return Result<CompleteVisitResponse>.Failure(ErrorCode.ServerError);
            }
        }
    }
}
