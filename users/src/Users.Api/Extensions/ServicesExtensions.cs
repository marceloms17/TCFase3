using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Users.Application.Abstractions;
using Users.Application.Services;
using Users.Application.Validations;
using Users.Domain.Repositories;
using Users.Domain.Services;
using Users.Infrastructure.Repositories;

namespace Users.Api.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class ServicesExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Repositories
            services.AddScoped<Users.Domain.Repositories.IUserRepository, UserRepository>();
            
            // Services
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAuthenticationService, AuthenticationService>();

            // Validators
            services.AddFluentValidationAutoValidation();
            services.AddValidatorsFromAssemblyContaining<CreateUserRequestValidator>();
            
            return services;
        }
    }
}
