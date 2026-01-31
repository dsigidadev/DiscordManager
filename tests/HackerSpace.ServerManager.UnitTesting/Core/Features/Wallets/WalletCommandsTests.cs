using FluentAssertions;
using HackerSpace.ServerManager.Core;
using HackerSpace.ServerManager.Core.Features.ViewModels;
using HackerSpace.ServerManager.Core.Features.Wallets.Commands.Add;
using HackerSpace.ServerManager.Core.Features.Wallets.Commands.WriteOff;
using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;
using Moq;
using System.Linq.Expressions;

namespace HackerSpace.ServerManager.UnitTesting.Core.Features.Wallets;

public class WalletCommandsTests
{
    private Mock<IUnitOfWork> _unitOfWork;
    private Mock<IRepository<Wallet>> _walletRepository;
    private Mock<IRepository<Transaction>> _transactionRepository;

    private Wallet mockWallet = new Wallet()
    {
        Balance = 100,
        Id = 1,
        Transactions = new()
    };

    [SetUp]
    public void Setup()
    {
        _unitOfWork = new Mock<IUnitOfWork>();
        _walletRepository = new Mock<IRepository<Wallet>>();
        _transactionRepository = new Mock<IRepository<Transaction>>();

        _unitOfWork.Setup(s => s.GetRepository<Wallet>()).Returns(_walletRepository.Object);
        _unitOfWork.Setup(s => s.GetRepository<Transaction>()).Returns(_transactionRepository.Object);
    }

    [Test]
    public async Task CreateWriteOffTransactionCommand_ShouldReturn_Success()
    {
        _walletRepository.Setup(w
            => w.FindAsync(
                It.IsAny<Expression<Func<Wallet, bool>>>(), 
                It.IsAny<Expression<Func<Wallet, object>>>()))
            .ReturnsAsync(new List<Wallet>() { mockWallet });

        var dealParams = new DealParameters(1, 2, 10, "Test");

        var handler = new CreateWriteOffTransactionCommandHandler(null, _unitOfWork.Object);
        var result = await handler.Handle(new CreateWriteOffTransactionCommand(dealParams),CancellationToken.None);

        result.Status.Should().BeTrue();
        result.Parameters.Amount.Should().Be(dealParams.Amount);
        result.Parameters.Receiver.Should().Be(dealParams.Receiver);
        result.Parameters.Sender.Should().Be(dealParams.Sender);
    }


    [Test]
    public async Task CreateWriteOffTransactionCommand_ShouldThrow_NotFoundException()
    {
        _walletRepository.Setup(w
            => w.FindAsync(
                It.IsAny<Expression<Func<Wallet, bool>>>(),
                It.IsAny<Expression<Func<Wallet, object>>>()))
            .ReturnsAsync(Enumerable.Empty<Wallet>);

        var dealParams = new DealParameters(1, 2, 10, "Test");

        var handler = new CreateWriteOffTransactionCommandHandler(null, _unitOfWork.Object);
        Func<Task> result = async () => await handler.Handle(new CreateWriteOffTransactionCommand(dealParams), CancellationToken.None);

        await result.Should().ThrowAsync<NotFoundException>();
    }

    [Test]
    public async Task CreateAnAddTransactionCommand_ShouldReturn_Success()
    {
        _walletRepository.Setup(w
            => w.FindAsync(
                It.IsAny<Expression<Func<Wallet, bool>>>(),
                It.IsAny<Expression<Func<Wallet, object>>>()))
            .ReturnsAsync(new List<Wallet>() { mockWallet });

        var dealParams = new DealParameters(1, 2, 10, "Test");

        var handler = new CreateAnAddTransactionCommandHandler(null, _unitOfWork.Object);
        var result = await handler.Handle(new CreateAnAddTransactionCommand(dealParams), CancellationToken.None);

        result.Status.Should().BeTrue();
        result.Parameters.Amount.Should().Be(dealParams.Amount);
        result.Parameters.Receiver.Should().Be(dealParams.Receiver);
        result.Parameters.Sender.Should().Be(dealParams.Sender);
    }

    [Test]
    public async Task CreateAnAddTransactionCommand_ShouldThrow_NotFoundException()
    {
        _walletRepository.Setup(w
            => w.FindAsync(
                It.IsAny<Expression<Func<Wallet, bool>>>(),
                It.IsAny<Expression<Func<Wallet, object>>>()))
            .ReturnsAsync(Enumerable.Empty<Wallet>);

        var dealParams = new DealParameters(1, 2, 10, "Test");

        var handler = new CreateAnAddTransactionCommandHandler(null, _unitOfWork.Object);
        Func<Task> result = async () => await handler.Handle(new CreateAnAddTransactionCommand(dealParams), CancellationToken.None);

        await result.Should().ThrowAsync<NotFoundException>();
    }
}
