using System.Reflection;
using DScratch.Transactions;

namespace DScratch.Client.Pages.Editor.Debugging;

internal static class StepsReflectionHelper
{
    public static StepData GetStepData(IStep step)
    {
        var type = step.GetType();
        var fields = type.GetFields(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);

        var valuesByFields = new Dictionary<string, string?>();
        foreach (var field in fields)
        {
            var fieldName = FormatFieldName(field.Name);
            valuesByFields[fieldName] = field.GetValue(step)?.ToString();
        }
        
        return new StepData(type.Name, valuesByFields);
    }

    private static string FormatFieldName(string rawName)
    {
        if (rawName.StartsWith('<') && rawName.EndsWith(">P", StringComparison.Ordinal))
        {
            return rawName[1..^2];
        }

        if (rawName.StartsWith('<') && rawName.EndsWith(">k__BackingField", StringComparison.Ordinal))
        {
            return rawName[1..^16];
        }

        return rawName;
    }
}

internal record StepData(string Name, IReadOnlyDictionary<string, string?> Fields);