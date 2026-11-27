using Microsoft.AspNetCore.Components;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Example;
public sealed class AuditedPropertyActivator(ILogger<AuditedPropertyActivator> log) : IComponentPropertyActivator
{
    private readonly ConcurrentDictionary<Type, Action<IServiceProvider, IComponent>> cache = new();
    public Action<IServiceProvider, IComponent> GetActivator([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] Type type)
    {
        if (cache.TryGetValue(type, out var existing))
            return existing;
        var injections = new List<(PropertyInfo Property, object? Key)>();
        for (var current = type; current is not null; current = current.BaseType)
            foreach (var property in current.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                if (property.GetCustomAttribute<InjectAttribute>()is { } attribute)
                    injections.Add((property, attribute.Key));
        Action<IServiceProvider, IComponent> activate = (services, component) =>
        {
            foreach (var(property, key)in injections)
            {
                var value = key is null ? services.GetRequiredService(property.PropertyType) : services.GetRequiredKeyedService(property.PropertyType, key);
                property.SetValue(component, value);
            }

            log.LogInformation("Activated {Count} injectable properties for {ComponentType}", injections.Count, type.FullName);
        };
        return cache.GetOrAdd(type, activate);
    }
}
