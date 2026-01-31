using HackerSpace.ServerManager.Domain.Entities;
using HackerSpace.ServerManager.Domain.Interfaces;
using HackerSpace.ServerManager.Web.Common.Constants;
using HackerSpace.ServerManager.Web.Common.Models;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;
using System.Net;
using System;
using MediatR;

namespace HackerSpace.ServerManager.Web.Common.Filters;


public class ApiKeyAuthEndpointFilter : Attribute, IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (!KeyIsExsist(context, out var extractedApiKey))
        {
            context.HttpContext.Response.StatusCode = 401;
            var result = Response<Unit>.Failure("API Key missing");
            await context.HttpContext.Response.WriteAsJsonAsync<Response<Unit>>(result);
            return;
        }

        var keyIsValid = await ValidateKeyAsync(context, extractedApiKey);
        if(!keyIsValid)
        {
            context.HttpContext.Response.StatusCode = 401;
            var result = Response<Unit>.Failure("Invalid API Key");
            await context.HttpContext.Response.WriteAsJsonAsync<Response<Unit>>(result);
            return;
        }
        await next();
    }
    
    private bool KeyIsExsist(ActionExecutingContext context, out StringValues key)
        => context
            .HttpContext.Request.Headers
            .TryGetValue(AuthConstant.ApiKeyHeaderName, out key);
    private async Task<bool> ValidateKeyAsync(ActionExecutingContext context, string key)
    {
        var unitOfWork = context
           .HttpContext.RequestServices
           .GetRequiredService<IUnitOfWork>();
        var botRepository = unitOfWork.GetRepository<Bot>();
        var bots = await botRepository.GetAllAsync();
        if (!bots.Any())
            return false;

        var apiKey = bots.Where(b => b.Key == key).FirstOrDefault();
        return apiKey is not null;
    }
}
