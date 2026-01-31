using FluentAssertions;
using HackerSpace.ServerManager.Core;
using HackerSpace.ServerManager.Core.Common.Interfaces;
using HackerSpace.ServerManager.Core.Features.Bots;
using HackerSpace.ServerManager.Core.Features.Bots.Query;
using HackerSpace.ServerManager.Core.Services;
using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;
using HackerSpace.ServerManager.Infrastructure.Repository;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.UnitTesting.Core.Features.Bots;

public class BotCommandsTests : FeaturesBase
{
    private Mock<IUnitOfWork> _unitOfWork;
    private Mock<IRepository<Bot>> _botRepository;
    private IKeyGenerator _keyGenerator;

    [SetUp]
    public void Setup()
    {
        _unitOfWork = new Mock<IUnitOfWork>();    
        _botRepository = new Mock<IRepository<Bot>>();
        _keyGenerator = new KeyGenerator();
    }

    [Test]
    public async Task CreateBotCommand_ShouldReturn_AccessKey()
    {
        _unitOfWork.Setup(s => s.GetRepository<Bot>()).Returns(_botRepository.Object);
        _botRepository.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Bot, bool>>>())).ReturnsAsync(Enumerable.Empty<Bot>());

        var handler = new CreateBotCommandHandler(_unitOfWork.Object, _keyGenerator);
        var result = await handler.Handle(new ServerManager.Core.Features.CreateBotCommand(1135932650226454669, "Sayen"), CancellationToken.None);

        result.Should().NotBeNull().And.HaveLength(64);    
    }

    [Test]
    public async Task CreateBotCommand_ShouldThrow_InvalidOperationException()
    {
        _unitOfWork.Setup(s => s.GetRepository<Bot>()).Returns(_botRepository.Object);
        _botRepository.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Bot, bool>>>())).ReturnsAsync(new List<Bot>() { new Bot()});

        var handler = new CreateBotCommandHandler(_unitOfWork.Object, _keyGenerator);
        Func<Task> result = async () 
            => await handler.Handle(new ServerManager.Core.Features.CreateBotCommand(1135932650226454669, "Sayen"), CancellationToken.None);

        await result.Should().ThrowAsync<InvalidOperationException>();
    }
}
