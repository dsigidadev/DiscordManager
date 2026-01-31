using HackerSpace.ServerManager.Core.Exceptions;
using HackerSpace.ServerManager.Domain;
using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace HackerSpace.ServerManager.Core.Features.Users.Commands.CreateUser;

public sealed class CreateUserCommandHandler
    : BaseFeature<User>, IRequestHandler<CreateUserCommand, ulong>
{
    private readonly IRepository<Statistics> _statisticsRepository;
    private readonly IRepository<Wallet> _walletRepository;
    private readonly IRepository<Inventory> _inventoryRepository;   
    private readonly ILogger<CreateUserCommandHandler> _logger;

    public CreateUserCommandHandler
        (IUnitOfWork unitOfWork, ILogger<CreateUserCommandHandler> logger) : base(unitOfWork)
    {
        _statisticsRepository = unitOfWork.GetRepository<Statistics>();
        _walletRepository = unitOfWork.GetRepository<Wallet>();
        _inventoryRepository = unitOfWork.GetRepository<Inventory>();
        _logger = logger;
    }

    public async Task<ulong> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var isAlredyExsist = await ExsistInSystemAsync(request.Information.UserId);
        if (isAlredyExsist)
            return request.Information.UserId;
       
        var userToDb = request.Information.AsUser();
        try
        {
            await UnitOfWork.BeginTransactionAsync();
            _logger.LogInformation($"Register a user in the system {request.Information.UserId}");
            await _statisticsRepository.InsertAsync(new Statistics(userToDb.Id));
            await _walletRepository.InsertAsync(new Wallet(userToDb.Id));
            await _inventoryRepository.InsertAsync(new Inventory()
            {
                Id = userToDb.Id
            });
            await Repository.InsertAsync(userToDb);
            await UnitOfWork.SaveChangesAsync();
            await UnitOfWork.CommitTransactionAsync();
            return userToDb.Id;

        }
        catch (Exception ex)
        {
            _logger.LogCritical($"При регистрации пользователя произошла ошибка. Транзакция отменена {ex.Message}");
            await UnitOfWork.RollbackTransaction();
            throw new RegistrationException("User", request.Information.UserId);
        }
    }

    public async Task<bool> ExsistInSystemAsync(ulong userId)
    {
        var user = await Repository.GetByIdAsync(userId);
        return user is not null;
    }
}
