using Estoque.Application.Interfaces.UseCases;
using Estoque.Application.UseCases.Product;
using Estoque.Application.UseCases.Stock;
using Estoque.Application.UseCases.User;
using Microsoft.Extensions.DependencyInjection;

namespace Estoque.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICreateUserUseCase, CreateUserUseCase>();
        services.AddScoped<IGetUserUseCase, GetUserUseCase>();
        services.AddScoped<IListUserUseCase, ListUserUseCase>();
        services.AddScoped<IUpdateUserUseCase, UpdateUserUseCase>();
        services.AddScoped<IDeleteUserUseCase, DeleteUserUseCase>();
        services.AddScoped<IAuthenticateUserUseCase, AuthenticateUserUseCase>();

        services.AddScoped<ICreateProductUseCase, CreateProductUseCase>();
        services.AddScoped<IGetProductUseCase, GetProductUseCase>();
        services.AddScoped<IListProductUseCase, ListProductUseCase>();
        services.AddScoped<IUpdateProductUseCase, UpdateProductUseCase>();
        services.AddScoped<IDeleteProductUseCase, DeleteProductUseCase>();

        services.AddScoped<IStockEntryUseCase, StockEntryUseCase>();
        services.AddScoped<IStockExitUseCase, StockExitUseCase>();
        services.AddScoped<IStockReservationUseCase, StockReservationUseCase>();
        services.AddScoped<IStockReservationCancelUseCase, StockReservationCancelUseCase>();
        services.AddScoped<IStockAdjustmentUseCase, StockAdjustmentUseCase>();
        services.AddScoped<IListStockMovementUseCase, ListStockMovementUseCase>();

        return services;
    }
}
