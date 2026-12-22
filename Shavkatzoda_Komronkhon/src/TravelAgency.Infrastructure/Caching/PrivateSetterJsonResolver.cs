using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace TravelAgency.Infrastructure.Caching;

/// <summary>
/// Позволяет сериализовать доменные сущности с приватными сеттерами и конструкторами
/// без добавления атрибутов сериализации в доменный слой.
/// </summary>
internal static class PrivateSetterJsonResolver
{
    public static readonly JsonSerializerOptions Options = new()
    {
        TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { IncludePrivateMembers } }
    };

    private static void IncludePrivateMembers(JsonTypeInfo typeInfo)
    {
        if (typeInfo.Kind != JsonTypeInfoKind.Object || !typeInfo.Type.Namespace!.StartsWith("TravelAgency.Domain", StringComparison.Ordinal))
            return;

        if (typeInfo.CreateObject is null)
        {
            var ctor = typeInfo.Type.GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, Type.EmptyTypes);
            if (ctor is not null)
                typeInfo.CreateObject = () => ctor.Invoke(null);
        }

        for (var i = typeInfo.Properties.Count - 1; i >= 0; i--)
        {
            var property = typeInfo.Properties[i];
            if (property.Set is not null)
                continue;

            var setter = (property.AttributeProvider as PropertyInfo)?.GetSetMethod(nonPublic: true);
            if (setter is null)
            {
                // Вычисляемые свойства (например, DurationDays) в кеш не пишем.
                typeInfo.Properties.RemoveAt(i);
                continue;
            }

            property.Set = (target, value) => setter.Invoke(target, [value]);
        }
    }
}
