using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MoodRoulette.Application.Interfaces;
using MoodRoulette.Application.Interfaces.Repositories;
using MoodRoulette.Domain.Entities;
using MoodRoulette.Infrastructure.Data;
using MoodRoulette.Infrastructure.Repositories;

namespace MoodRoulette.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

        services.AddScoped<IActivityFeedbackRepository, ActivityFeedbackRepository>();
        services.AddScoped<IActivityRepository, ActivityRepository>();
        services.AddScoped<IMoodRepository, MoodRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}