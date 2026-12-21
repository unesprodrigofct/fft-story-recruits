using System.Text.Json;

namespace FftStoryRecruits.Application.Packaging;

public static class ModStudioQuestPackageValidator
{
    public const string SupportedFormat = "Mod Studio side quest";
    public const int SupportedVersion = 1;
    public const int MaximumScriptBytes = 0x2800 - 4;

    public static QuestPackageValidationResult Validate(
        string questJson,
        IReadOnlyDictionary<string, byte[]> scripts)
    {
        ArgumentNullException.ThrowIfNull(questJson);
        ArgumentNullException.ThrowIfNull(scripts);

        var issues = new List<QuestPackageIssue>();
        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(questJson);
        }
        catch (JsonException exception)
        {
            issues.Add(new QuestPackageIssue(QuestPackageIssueCode.InvalidJson, exception.Message));
            return new QuestPackageValidationResult(issues);
        }

        using (document)
        {
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
            {
                issues.Add(new QuestPackageIssue(
                    QuestPackageIssueCode.InvalidJson,
                    "Quest manifest root must be a JSON object."));
                return new QuestPackageValidationResult(issues);
            }

            if (!TryGetProperty(root, "Format", out var format)
                || format.ValueKind != JsonValueKind.String
                || format.GetString() != SupportedFormat)
            {
                issues.Add(new QuestPackageIssue(
                    QuestPackageIssueCode.UnsupportedFormat,
                    $"Quest format must be '{SupportedFormat}'."));
            }

            if (!TryGetProperty(root, "Version", out var version)
                || version.ValueKind != JsonValueKind.Number
                || !version.TryGetInt32(out var versionNumber)
                || versionNumber != SupportedVersion)
            {
                issues.Add(new QuestPackageIssue(
                    QuestPackageIssueCode.UnsupportedVersion,
                    $"Quest version must be {SupportedVersion}."));
            }

            if (!TryGetProperty(root, "Events", out var events)
                || events.ValueKind != JsonValueKind.Array
                || events.GetArrayLength() == 0)
            {
                issues.Add(new QuestPackageIssue(
                    QuestPackageIssueCode.MissingEvents,
                    "Quest manifest must contain at least one event."));
                return new QuestPackageValidationResult(issues);
            }

            foreach (var eventElement in events.EnumerateArray())
            {
                if (eventElement.ValueKind != JsonValueKind.Object)
                {
                    issues.Add(new QuestPackageIssue(
                        QuestPackageIssueCode.InvalidEvent,
                        "Quest event must be a JSON object."));
                    continue;
                }

                if (TryGetProperty(eventElement, "Battle", out _))
                {
                    continue;
                }

                if (!TryGetProperty(eventElement, "Script", out var scriptElement)
                    || scriptElement.ValueKind != JsonValueKind.String)
                {
                    issues.Add(new QuestPackageIssue(
                        QuestPackageIssueCode.InvalidEvent,
                        "Non-battle event must name its script."));
                    continue;
                }

                var scriptPath = scriptElement.GetString() ?? "";
                if (!IsSafeRelativePath(scriptPath))
                {
                    issues.Add(new QuestPackageIssue(
                        QuestPackageIssueCode.InvalidScriptPath,
                        $"Script path '{scriptPath}' must be relative and remain inside the quest folder."));
                    continue;
                }

                if (!scripts.TryGetValue(scriptPath, out var script))
                {
                    issues.Add(new QuestPackageIssue(
                        QuestPackageIssueCode.MissingScript,
                        $"Script '{scriptPath}' was not included in the package."));
                    continue;
                }

                if (script.Length == 0 || script.Length > MaximumScriptBytes)
                {
                    issues.Add(new QuestPackageIssue(
                        QuestPackageIssueCode.ScriptTooLarge,
                        $"Script '{scriptPath}' must contain 1 to {MaximumScriptBytes} bytes."));
                }
            }
        }

        return new QuestPackageValidationResult(issues.AsReadOnly());
    }

    private static bool IsSafeRelativePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || Path.IsPathRooted(path) || path.Contains('\\'))
        {
            return false;
        }

        return path.Split('/').All(segment =>
            segment.Length > 0
            && segment != "."
            && segment != "..");
    }

    private static bool TryGetProperty(JsonElement element, string name, out JsonElement value)
    {
        foreach (var property in element.EnumerateObject())
        {
            if (string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                value = property.Value;
                return true;
            }
        }

        value = default;
        return false;
    }
}
