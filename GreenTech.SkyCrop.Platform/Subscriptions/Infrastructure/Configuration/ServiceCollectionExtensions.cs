using GreenTech.SkyCrop.Platform.Subscriptions.Application.CommandServices;
using GreenTech.SkyCrop.Platform.Subscriptions.Application.Internal.CommandServices;
using GreenTech.SkyCrop.Platform.Subscriptions.Application.Internal.QueryServices;
using GreenTech.SkyCrop.Platform.Subscriptions.Application.OutboundServices;
using GreenTech.SkyCrop.Platform.Subscriptions.Application.QueryServices;
using GreenTech.SkyCrop.Platform.Subscriptions.Domain.Repositories;
using GreenTech.SkyCrop.Platform.Subscriptions.Infrastructure.Payments.PayPal.Configuration;
using GreenTech.SkyCrop.Platform.Subscriptions.Infrastructure.Payments.PayPal.Services;
using GreenTech.SkyCrop.Platform.Subscriptions.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace GreenTech.SkyCrop.Platform.Subscriptions.Infrastructure.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSubscriptionsContext(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<PayPalSettings>(configuration.GetSection(PayPalSettings.SectionName));
        services.AddSingleton<PayPalTokenCache>();
        services.AddHttpClient<IPayPalGateway, PayPalGateway>();

        services.AddScoped<ISubscriptionPlanRepository, SubscriptionPlanRepository>();
        services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<ISubscriptionUnitOfWork, SubscriptionUnitOfWork>();

        services.AddScoped<ISubscriptionPlanQueryService, SubscriptionPlanQueryService>();
        services.AddScoped<ISubscriptionQueryService, SubscriptionQueryService>();
        services.AddScoped<IPaymentQueryService, PaymentQueryService>();
        services.AddScoped<ISubscriptionCommandService, SubscriptionCommandService>();
        services.AddScoped<IPaymentCommandService, PaymentCommandService>();

        return services;
    }
}
