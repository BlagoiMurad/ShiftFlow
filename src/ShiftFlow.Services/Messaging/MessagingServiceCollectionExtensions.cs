using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ShiftFlow.Services.Messaging;

public static class MessagingServiceCollectionExtensions
{
    /// <summary>
    /// Регистрира съобщенията. При RabbitMQ:Enabled = true се използва RabbitMQ
    /// (публикуване + фонов consumer), иначе събитията само се записват в лога.
    /// </summary>
    public static IServiceCollection AddShiftFlowMessaging(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(RabbitMqOptions.SectionName);
        services.Configure<RabbitMqOptions>(section);

        if (section.GetValue<bool>(nameof(RabbitMqOptions.Enabled)))
        {
            services.AddSingleton<RabbitMqConnection>();
            services.AddSingleton<IMessagePublisher, RabbitMqMessagePublisher>();
            services.AddHostedService<NotificationConsumer>();
        }
        else
        {
            services.AddSingleton<IMessagePublisher, LoggingMessagePublisher>();
        }

        return services;
    }
}
