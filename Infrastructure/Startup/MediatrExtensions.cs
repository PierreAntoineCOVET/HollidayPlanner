using MediatR;
using MediatR.Extensions.FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Infrastructure.Startup
{
    public static class MediatrExtensions
    {
        public static void AddMediatR(this IServiceCollection services)
        {
            var eventHandlerAssembly = Assembly.Load("Application");

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(eventHandlerAssembly))
                //.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>))
                .AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>))
                .AddFluentValidation([eventHandlerAssembly]);
        }
    }
}
