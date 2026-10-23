using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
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
    public sealed class CreateGuestGroupHandler : IRequestHandler<CreateGuestGroupCommand, Result<CreateGuestGroupResponse>>
    {
        private readonly IGuestGroupRepository _guestGroupRepository;
        private readonly IRestaurantTableRepository _restaurantTableRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly SeatingService _seatingService;
        private readonly TimeProvider _timeProvider;
        private readonly ILogger<CreateGuestGroupHandler> _logger;

        public CreateGuestGroupHandler(IGuestGroupRepository guestGroupRepository, IRestaurantTableRepository restaurantTableRepository, IUnitOfWork unitOfWork, SeatingService seatingService, TimeProvider timeProvider, ILogger<CreateGuestGroupHandler> logger)
        {
            _guestGroupRepository = guestGroupRepository;
            _restaurantTableRepository = restaurantTableRepository;
            _unitOfWork = unitOfWork;
            _seatingService = seatingService;
            _timeProvider = timeProvider;
            _logger = logger;
        }

        public async Task<Result<CreateGuestGroupResponse>> Handle(CreateGuestGroupCommand request, CancellationToken cancellationToken)
        {
            var retryPipeline = _unitOfWork.CreateDeadlockRetryPipeline<CreateGuestGroupResponse>();

            try
            {
                return await retryPipeline.ExecuteAsync(async token => await _unitOfWork.ExecuteInTransactionAsync(IsolationLevel.Serializable, async transactionToken =>
                {
                    var createdGroup = new GuestGroup
                    {
                        Size = request.Size,
                        ArrivedAt = _timeProvider.GetUtcNow().UtcDateTime
                    };

                    RestaurantTable? table = default;
                    
                    bool earlierSuitableGroupExists = await _guestGroupRepository.HasEarlierSuitableGroupAsync(request.Size, transactionToken);
                    if (!earlierSuitableGroupExists)
                    {
                        var tables = await _restaurantTableRepository.GetTablesForGroupAsync(request.Size, transactionToken);
                        table = _seatingService.GetProperTable(tables);
                    }

                    if (table is not null)
                    {
                        createdGroup.Table = table;
                        createdGroup.Status = GuestGroupStatus.Seated;
                    }
                    else
                    {
                        createdGroup.Status = GuestGroupStatus.Waiting;
                    }

                    await _guestGroupRepository.AddAsync(createdGroup, transactionToken);
                    await _unitOfWork.SaveChangesAsync(transactionToken);

                    return Result<CreateGuestGroupResponse>.Success(MapToCreateGuestGroup(createdGroup));

                }, token), cancellationToken);
            }
            catch (SqlException exception) when (exception.Number == 1205)
            {
                _logger.LogError(exception, "Failed to create guest group with size {Size} after all deadlock retry attempts.", request.Size);

                return Result<CreateGuestGroupResponse>.Failure(ErrorCode.ServerError);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Failed to create guest group with size {Size}.", request.Size);
                return Result<CreateGuestGroupResponse>.Failure(ErrorCode.ServerError);
            }
        }
    }
}
