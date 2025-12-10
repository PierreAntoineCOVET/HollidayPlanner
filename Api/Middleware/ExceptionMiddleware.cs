
using FluentValidation;
using Microsoft.AspNetCore.Http;
using System.Globalization;
using System.Net;

namespace Infrastructure.Middleware
{
    public class ExceptionMiddleware: IMiddleware
    {
        public ExceptionMiddleware()
        {
            
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (ValidationException ex)
            {
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;

                await context.Response.WriteAsJsonAsync(ex.Errors.Select(error => error.ErrorMessage));
                
                return;
            }
        }
    }
}
