using Microsoft.EntityFrameworkCore.Scaffolding;
using Microsoft.EntityFrameworkCore.Scaffolding.Internal;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Scaffolding;

/// <summary>
/// Предоставляет удобные методы для замены сервиса другой реализацией.
/// </summary>
public static class ServiceCollectionExtensions
{
    internal static void AddFiltering(this IServiceCollection serviceCollection)
    {
        serviceCollection.Replace<IScaffoldingModelFactory, FilteringScaffoldingModelFactory>();
    }

    internal static void AddWorkarounds(this IServiceCollection serviceCollection)
    {
        serviceCollection.Replace<ICSharpUtilities, WorkaroundCSharpUtilities>();
    }

    /// <summary>
    /// Заменяет сервисы, определяемые типом <typeparamref name="TService"/>, на реализацию, предоставляемую типом <typeparamref name="TImplementation"/>.
    /// </summary>
    /// <param name="serviceCollection">Коллекция сервисов времени разработки.</param>
    /// <typeparam name="TService">Тип сервиса для замены.</typeparam>
    /// <typeparam name="TImplementation">Тип реализации для замененного сервиса.</typeparam>
    public static void Replace<TService, TImplementation>(this IServiceCollection serviceCollection)
    {
        serviceCollection.Replace(typeof(TService), typeof(TImplementation));
    }

    /// <summary>
    /// Заменяет сервисы, определяемые <paramref name="serviceType"/>, на реализацию, предоставляемую <paramref name="implementationType"/>.
    /// </summary>
    /// <param name="serviceCollection">Коллекция сервисов времени разработки.</param>
    /// <param name="serviceType">Тип сервиса для замены.</param>
    /// <param name="implementationType">Тип реализации для замененного сервиса.</param>
    private static void Replace(this IServiceCollection serviceCollection, Type serviceType, Type implementationType)
    {
        foreach (var serviceDescriptor in serviceCollection.Where(e => e.ServiceType == serviceType).ToList()
                     .Select(originalServiceDescriptor => new ServiceDescriptor(serviceType, implementationType, originalServiceDescriptor.Lifetime)))
        {
            serviceCollection.Replace(serviceDescriptor);
        }
    }
}