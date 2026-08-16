using Application.Attributes;
using Application.Interfaces;
using System.Reflection;
using System.Text.Json;

namespace Application.Helper;

public static class AuditSerializer
{
    public static string Serialize(object request)
    {
        var type = request.GetType();

        var values = type
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .ToDictionary(
                p => p.Name,
                p =>
                {
                    var redact =
                        p.GetCustomAttribute<AuditRedactAttribute>();

                    return redact is not null
                        ? "***REDACTED***"
                        : p.GetValue(request);
                });

        return JsonSerializer.Serialize(values);
    }
}