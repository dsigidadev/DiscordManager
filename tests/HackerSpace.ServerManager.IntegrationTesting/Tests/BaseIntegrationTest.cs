using HackerSpace.ServerManager.Core.Features;
using HackerSpace.ServerManager.Domain.Interfaces;
using HackerSpace.ServerManager.Infrastructure;
using HackerSpace.ServerManager.IntegrationTesting.Base;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerSpace.ServerManager.IntegrationTesting.Tests;

public class BaseIntegrationTest : IClassFixture<IntegrationTestFactory<Program, PostgreDbContext>>
{
    protected readonly IntegrationTestFactory<Program, PostgreDbContext> Factory;
    protected IServiceScope Scope => Factory.Services.CreateScope();
    public BaseIntegrationTest(IntegrationTestFactory<Program, PostgreDbContext> factory) => Factory = factory;

    protected async Task<string> AddFixtureApiKey()
    {
        using (var scope = Scope)
        {
            var scopedServices = scope.ServiceProvider;
            var unitOfWork = scopedServices.GetRequiredService<IUnitOfWork>();
            var mediator = scopedServices.GetRequiredService<IMediator>();
            return await mediator.Send(new CreateBotCommand(1, "Test"));
        }
    }

}
