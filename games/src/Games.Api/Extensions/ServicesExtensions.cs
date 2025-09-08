using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Games.Application.Validations;
using Games.Domain.Repositories;
using Games.Application.Services;
using Games.Domain.Services;
using Games.Infrastructure.Repositories;

namespace Games.Api.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class ServicesExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Repositories
            services.AddScoped<IGameRepository, GameRepository>();
            
            // Services
            services.AddScoped<IGameService, GameService>();

            // Validators
            services.AddFluentValidationAutoValidation();
            services.AddValidatorsFromAssemblyContaining<CreateGameRequestValidator>();
            
            return services;
        }
    }
}
