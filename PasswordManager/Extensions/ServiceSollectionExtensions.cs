using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PasswordManager.Services.Interfaces;

namespace PasswordManager.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDecoratedSingleton<TInterface, TImplementation, TDecorator>(
            this IServiceCollection services,
            Func<IServiceProvider, TImplementation>? implementationFactory = null)
            where TInterface : class
            where TImplementation : class, TInterface
            where TDecorator : class, TInterface
        {
            if (implementationFactory != null)
            {
                services.AddSingleton(implementationFactory);
            }
            else
            {
                services.AddSingleton<TImplementation>();
            }

            services.AddSingleton<TInterface>(provider =>
            {
                var original = provider.GetRequiredService<TImplementation>();
                var logger = provider.GetRequiredService<ILogger>();
                return (TInterface)Activator.CreateInstance(typeof(TDecorator), original, logger)
                    ?? throw new InvalidOperationException("Не удалось создать декоратор");
            });

            return services;
        }
    }
}
