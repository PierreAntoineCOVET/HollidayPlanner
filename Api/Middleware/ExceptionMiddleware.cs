
using FluentValidation;
using Microsoft.AspNetCore.Http;
using System.Globalization;
using System.Net;

namespace Infrastructure.Middleware
{
    public class ExceptionMiddleware: IMiddleware
    {
        private readonly ILogger<ExceptionMiddleware> Logger;

        public ExceptionMiddleware(ILogger<ExceptionMiddleware> logger)
        {
            Logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (ValidationException vex)
            {
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;

                await context.Response.WriteAsJsonAsync(vex.Errors.Select(error => error.ErrorMessage));

                return;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "An unexpected error occurred.");
            }
        }
    }
}
