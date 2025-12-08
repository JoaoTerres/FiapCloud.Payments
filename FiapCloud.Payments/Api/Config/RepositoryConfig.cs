using FiapCloud.Payments.Infra.Repositories;
using FiapCloud.Payments.Infra.Repositories.Interfaces;

namespace FiapCloud.Payments.Api.Config;

public static class RepositoryConfig
{
    public static IServiceCollection AddRepositoryConfiguration(this IServiceCollection services)
    {
        services.AddScoped<IWalletRepository, WalletRepository>();
        services.AddScoped<ITransactionHistoryRepository, TransactionHistoryRepository>();


        return services;
    }
}

