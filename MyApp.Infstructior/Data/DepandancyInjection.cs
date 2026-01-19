using Hotel.Application.DTOs.AuthDto;
using Hotel.Application.Intarface.Reposetory;
using Hotel.Application.Intarface.Serveces;
using Hotel.Domen.Entitys;
using Hotel.Infstructior.Reposetory;
using Hotel.Infstructior.Serveces;
using Hotel.Infstructior.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Wasfaty.Application.Interfaces;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        //Repositories

        services.AddScoped<IUserReposetory, UserReposetory>();
        services.AddScoped<IGuestsReposetory, GuestsReposetory>();
        services.AddScoped<IBookingReposetory, BookingReposetory>();
        services.AddScoped<IRoomReposetory, RoomReposetory>();
        services.AddScoped<IStockMovementReposetory, StockMovementReposetory>();
        services.AddScoped<IitemsReposetory, ItemsReposetory>();

        // Services

        services.AddScoped<IUserServces, UserServces>();
        services.AddScoped<IGuestsServces, GuestsServces>();
        services.AddScoped<IBookServces, BookingServces>();
        services.AddScoped<IRoomServces, RoomServces>();
        services.AddScoped<IStockMovementServces, StockMovementServces>();
        services.AddScoped<IitemsServces, ItemsServces>();
        services.AddScoped<IAuthService, AuthService>();

        //Security
        //services.AddScoped<IPasswordHasher<Users>, PasswordHasher<Users>>();

        services.AddScoped<IPasswordHasher<object>, PasswordHasher<object>>();

        //🔐JWT (Infrastructure Responsibility)
        services.Configure<JwT>(configuration.GetSection("Jwt"));
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
