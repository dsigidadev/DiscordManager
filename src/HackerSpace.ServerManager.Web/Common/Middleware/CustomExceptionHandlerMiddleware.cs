using System.Net;
using FluentValidation;
using HackerSpace.ServerManager.Core;
using HackerSpace.ServerManager.Core.Exceptions;
using MediatR;
using NotFoundException = HackerSpace.ServerManager.Core.NotFoundException;

namespace HackerSpace.ServerManager.Web.Common.Middleware
{
    public class CustomExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;

        public CustomExceptionHandlerMiddleware(RequestDelegate next) =>
            _next = next;

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception exception)
            {
                await HandleExceptionAsync(context, exception);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var logger = context.RequestServices.GetService<ILogger<CustomExceptionHandlerMiddleware>>();
            var statusCode = 0;
            Response<Unit> response = null;
            switch (exception)
            {
                case RegistrationException registrationException:
                    statusCode = 321;
                    response = Response<Unit>.Failure("User not registered in the system");
                    logger.LogError($"User not registered in the system");
                    break;
                case ValidationException validationException:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    response = Response<Unit>.Failure(validationException.Source);
                    logger.LogError($"{statusCode}, {exception.Message}");
                    break;
                case NotFoundException notFound:
                    statusCode = (int)HttpStatusCode.NotFound;
                    response = Response<Unit>.Failure(notFound.Message);
                    logger.LogError($"{statusCode}, {exception.Message}");
                    break;
                case OperationException operationException:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    response = Response<Unit>.Failure(operationException.Message);
                    logger.LogError($"{statusCode}, {exception.Message}");
                    break;
                default:
                    statusCode = (int)HttpStatusCode.InternalServerError;
                    response = Response<Unit>.Failure(exception.Message);
                    logger.LogError($"{statusCode}, {exception.Message}");
                    break;
            }
            
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;
            return context.Response.WriteAsJsonAsync(response);
        }
    }
}
