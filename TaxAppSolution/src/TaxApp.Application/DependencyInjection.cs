using Microsoft.Extensions.DependencyInjection;
using TaxApp.Application.Interfaces;
using TaxApp.Application.Services;

namespace TaxApp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IIncomeService, IncomeService>();
        services.AddScoped<IExpenseService, ExpenseService>();
        services.AddScoped<ISlipService, SlipService>();
        services.AddScoped<ITaxService, TaxService>();
        return services;
    }
}
