using FluentAssertions;
using HackerSpace.ServerManager.Core;
using HackerSpace.ServerManager.Core.Common.Interfaces;
using HackerSpace.ServerManager.Core.Features.Bots.Query;
using HackerSpace.ServerManager.Core.Services;
using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.UnitTesting.Core.Features.Bots;

public class BotQueriesTests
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
    public async Task GetBotKeyByExternalId_ShouldReturn_ValidKey()
    {
        var validBot = new Bot()
        {
            Id = 1,
            ExternalId = 1135932650226454669,
            Key = "d2QY8vcepocQGEoafhlrdH8htprMQ5wNmnR3hWGkMAAF9Kix3RbcijhP0hbcdrLx",
            Name = "Sayen"
        };
        _unitOfWork.Setup(s => s.GetRepository<Bot>()).Returns(_botRepository.Object);
        _botRepository.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Bot, bool>>>())).ReturnsAsync(new List<Bot>() { validBot });

        var handler = new GetBotKeyByExternalIdQueryHandler(_unitOfWork.Object);
        var result = await handler.Handle(new GetBotKeyByExternalIdQuery(1135932650226454669), CancellationToken.None);

        result.Should().NotBeNull().And.HaveLength(64);
    }

    [Test]
    public async Task GetBotKeyByExternalId_ShouldThrow_NotFoundException()
    {
        _unitOfWork.Setup(s => s.GetRepository<Bot>()).Returns(_botRepository.Object);
        _botRepository.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Bot, bool>>>())).ReturnsAsync(Enumerable.Empty<Bot>());

        var handler = new GetBotKeyByExternalIdQueryHandler(_unitOfWork.Object);
        Func<Task> result = async ()
            => await handler.Handle(new GetBotKeyByExternalIdQuery(328507829600256000), CancellationToken.None);

        await result.Should().ThrowAsync<NotFoundException>();
    }
}
