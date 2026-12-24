using System.Text.Json;

namespace FftStoryRecruits.Application.Packaging;

public static class ModStudioQuestPackageValidator
{
    public const string SupportedFormat = "Mod Studio side quest";
    public const int SupportedVersion = 1;
    public const int MaximumScriptBytes = 0x2800 - 4;

    public static QuestPackageValidationResult Validate(
        string questJson,
        IReadOnlyDictionary<string, byte[]> scripts,
        IReadOnlyDictionary<string, byte[]>? battleFiles = null)
    {
        ArgumentNullException.ThrowIfNull(questJson);
        ArgumentNullException.ThrowIfNull(scripts);
        battleFiles ??= new Dictionary<string, byte[]>();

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

            var battleNames = ReadBattles(root, battleFiles, issues);
            var eventNames = new HashSet<string>(StringComparer.Ordinal);
            foreach (var eventElement in events.EnumerateArray())
            {
                if (eventElement.ValueKind == JsonValueKind.Object
                    && TryGetProperty(eventElement, "Name", out var name)
                    && name.ValueKind == JsonValueKind.String
                    && !string.IsNullOrWhiteSpace(name.GetString()))
                {
                    eventNames.Add(name.GetString()!);
                }
            }

            ValidateMarker(root, issues);
            var flags = ReadFlags(root, issues);
            var rumorReadFlags = ReadRumors(root, flags, issues);
            ValidateStarts(root, eventNames, flags, rumorReadFlags, issues);

            foreach (var eventElement in events.EnumerateArray())
            {
                if (eventElement.ValueKind != JsonValueKind.Object)
                {
                    issues.Add(new QuestPackageIssue(
                        QuestPackageIssueCode.InvalidEvent,
                        "Quest event must be a JSON object."));
                    continue;
                }

                ValidateNextEvent(eventElement, eventNames, issues);

                if (TryGetProperty(eventElement, "Battle", out _))
                {
                    ValidateBattleEvent(eventElement, battleNames, eventNames, issues);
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

    private static void ValidateMarker(JsonElement root, ICollection<QuestPackageIssue> issues)
    {
        if (!TryGetProperty(root, "Marker", out var marker))
        {
            return;
        }

        var value = marker.ValueKind == JsonValueKind.String ? marker.GetString() : null;
        if (value is null
            || value.Length != 7
            || value[0] != '#'
            || !value.AsSpan(1).ToArray().All(Uri.IsHexDigit))
        {
            issues.Add(new QuestPackageIssue(
                QuestPackageIssueCode.InvalidMarker,
                "Quest Marker must be a color in #RRGGBB format."));
        }
    }

    private static HashSet<string> ReadFlags(
        JsonElement root,
        ICollection<QuestPackageIssue> issues)
    {
        var flags = new HashSet<string>(StringComparer.Ordinal);
        if (!TryGetProperty(root, "Flags", out var flagArray))
        {
            return flags;
        }

        if (flagArray.ValueKind != JsonValueKind.Array)
        {
            issues.Add(new QuestPackageIssue(
                QuestPackageIssueCode.InvalidRumor,
                "Quest Flags must be an array of names."));
            return flags;
        }

        foreach (var flag in flagArray.EnumerateArray())
        {
            if (flag.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(flag.GetString()))
            {
                issues.Add(new QuestPackageIssue(
                    QuestPackageIssueCode.InvalidRumor,
                    "Quest flag names must be non-empty strings."));
                continue;
            }

            flags.Add(flag.GetString()!);
        }

        return flags;
    }

    private static HashSet<string> ReadRumors(
        JsonElement root,
        IReadOnlySet<string> flags,
        ICollection<QuestPackageIssue> issues)
    {
        var readFlags = new HashSet<string>(StringComparer.Ordinal);
        if (!TryGetProperty(root, "Rumors", out var rumors))
        {
            return readFlags;
        }

        if (rumors.ValueKind != JsonValueKind.Array)
        {
            issues.Add(new QuestPackageIssue(
                QuestPackageIssueCode.InvalidRumor,
                "Quest Rumors must be an array."));
            return readFlags;
        }

        foreach (var rumor in rumors.EnumerateArray())
        {
            if (rumor.ValueKind != JsonValueKind.Object
                || !HasNonEmptyString(rumor, "Name")
                || !HasNonEmptyString(rumor, "Title")
                || !HasNonEmptyString(rumor, "Text")
                || !TryGetProperty(rumor, "Read", out var read)
                || read.ValueKind != JsonValueKind.String
                || string.IsNullOrWhiteSpace(read.GetString()))
            {
                issues.Add(new QuestPackageIssue(
                    QuestPackageIssueCode.InvalidRumor,
                    "Each quest rumor must have a name, title, text, and read flag."));
                continue;
            }

            var readFlag = read.GetString()!;
            if (!flags.Contains(readFlag))
            {
                issues.Add(new QuestPackageIssue(
                    QuestPackageIssueCode.UnresolvedEventReference,
                    $"Rumor '{GetString(rumor, "Name")}' reads undeclared quest flag '{readFlag}'."));
            }

            readFlags.Add(readFlag);
        }

        return readFlags;
    }

    private static void ValidateStarts(
        JsonElement root,
        IReadOnlySet<string> eventNames,
        IReadOnlySet<string> flags,
        IReadOnlySet<string> rumorReadFlags,
        ICollection<QuestPackageIssue> issues)
    {
        if (!TryGetProperty(root, "Starts", out var starts))
        {
            return;
        }

        if (starts.ValueKind != JsonValueKind.Array)
        {
            issues.Add(new QuestPackageIssue(
                QuestPackageIssueCode.InvalidStart,
                "Quest Starts must be an array."));
            return;
        }

        foreach (var start in starts.EnumerateArray())
        {
            if (start.ValueKind != JsonValueKind.Object
                || !TryGetProperty(start, "Place", out var place)
                || !IsValidPlace(place)
                || !HasNonEmptyString(start, "Event")
                || !TryGetProperty(start, "When", out var conditions)
                || conditions.ValueKind != JsonValueKind.Array)
            {
                issues.Add(new QuestPackageIssue(
                    QuestPackageIssueCode.InvalidStart,
                    "Each quest start must have a valid Place, Event, and When array."));
                continue;
            }

            var eventName = GetString(start, "Event")!;
            if (!eventNames.Contains(eventName))
            {
                issues.Add(new QuestPackageIssue(
                    QuestPackageIssueCode.UnresolvedEventReference,
                    $"Quest start references undeclared event '{eventName}'."));
            }

            var gatedReadFlags = new HashSet<string>(StringComparer.Ordinal);
            foreach (var condition in conditions.EnumerateArray())
            {
                if (condition.ValueKind != JsonValueKind.Object
                    || !TryGetProperty(condition, "Flag", out var flag)
                    || flag.ValueKind != JsonValueKind.String)
                {
                    continue;
                }

                var flagName = flag.GetString()!;
                if (!flags.Contains(flagName))
                {
                    issues.Add(new QuestPackageIssue(
                        QuestPackageIssueCode.UnresolvedEventReference,
                        $"Quest start references undeclared flag '{flagName}'."));
                    continue;
                }

                if (!TryGetProperty(condition, "Is", out var value)
                    || value.ValueKind != JsonValueKind.Number
                    || !value.TryGetInt32(out var flagValue)
                    || flagValue is not (0 or 1))
                {
                    issues.Add(new QuestPackageIssue(
                        QuestPackageIssueCode.InvalidStart,
                        $"Quest start flag condition '{flagName}' must test Is as 0 or 1."));
                    continue;
                }

                if (flagValue == 1 && rumorReadFlags.Contains(flagName))
                {
                    gatedReadFlags.Add(flagName);
                }
            }

            foreach (var readFlag in rumorReadFlags)
            {
                if (!gatedReadFlags.Contains(readFlag))
                {
                    issues.Add(new QuestPackageIssue(
                        QuestPackageIssueCode.UnresolvedEventReference,
                        $"Quest start at '{eventName}' must wait for rumor read flag '{readFlag}' to equal 1."));
                }
            }
        }
    }

    private static void ValidateNextEvent(
        JsonElement eventElement,
        IReadOnlySet<string> eventNames,
        ICollection<QuestPackageIssue> issues)
    {
        if (!TryGetProperty(eventElement, "Setup", out var setup))
        {
            return;
        }

        if (setup.ValueKind != JsonValueKind.Object)
        {
            issues.Add(new QuestPackageIssue(
                QuestPackageIssueCode.InvalidEvent,
                "Event Setup must be an object."));
            return;
        }

        if (!TryGetProperty(setup, "NextEvent", out var nextEvent))
        {
            return;
        }

        if (nextEvent.ValueKind != JsonValueKind.String
            || string.IsNullOrWhiteSpace(nextEvent.GetString())
            || !eventNames.Contains(nextEvent.GetString()!))
        {
            issues.Add(new QuestPackageIssue(
                QuestPackageIssueCode.UnresolvedEventReference,
                "Event Setup NextEvent must name a declared quest event."));
        }
    }

    private static bool IsValidPlace(JsonElement place)
        => place.ValueKind == JsonValueKind.Number
            ? place.TryGetInt32(out var number) && number is >= 0 and < 47
            : place.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(place.GetString());

    private static bool HasNonEmptyString(JsonElement element, string propertyName)
        => TryGetProperty(element, propertyName, out var value)
            && value.ValueKind == JsonValueKind.String
            && !string.IsNullOrWhiteSpace(value.GetString());

    private static string? GetString(JsonElement element, string propertyName)
        => TryGetProperty(element, propertyName, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private static HashSet<string> ReadBattles(
        JsonElement root,
        IReadOnlyDictionary<string, byte[]> battleFiles,
        ICollection<QuestPackageIssue> issues)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);
        if (!TryGetProperty(root, "Battles", out var battles))
        {
            return names;
        }

        if (battles.ValueKind != JsonValueKind.Array)
        {
            issues.Add(new QuestPackageIssue(
                QuestPackageIssueCode.InvalidBattleFile,
                "Quest Battles must be an array."));
            return names;
        }

        foreach (var battle in battles.EnumerateArray())
        {
            if (battle.ValueKind != JsonValueKind.Object
                || !TryGetProperty(battle, "Name", out var name)
                || name.ValueKind != JsonValueKind.String
                || string.IsNullOrWhiteSpace(name.GetString())
                || !TryGetProperty(battle, "Units", out var units)
                || units.ValueKind != JsonValueKind.String
                || string.IsNullOrWhiteSpace(units.GetString()))
            {
                issues.Add(new QuestPackageIssue(
                    QuestPackageIssueCode.InvalidBattleFile,
                    "Each quest battle must name itself and a unit file."));
                continue;
            }

            var battleName = name.GetString()!;
            if (!names.Add(battleName))
            {
                issues.Add(new QuestPackageIssue(
                    QuestPackageIssueCode.InvalidBattleFile,
                    $"Battle '{battleName}' is declared more than once."));
            }

            var battlePath = units.GetString()!;
            if (!IsSafeRelativePath(battlePath))
            {
                issues.Add(new QuestPackageIssue(
                    QuestPackageIssueCode.InvalidBattleFile,
                    $"Battle unit path '{battlePath}' must be relative and remain inside the quest folder."));
                continue;
            }

            if (!battleFiles.TryGetValue(battlePath, out var battleData))
            {
                issues.Add(new QuestPackageIssue(
                    QuestPackageIssueCode.MissingBattleFile,
                    $"Battle unit file '{battlePath}' was not included in the package."));
            }
            else if (battleData.Length != 16 * 40)
            {
                issues.Add(new QuestPackageIssue(
                    QuestPackageIssueCode.InvalidBattleFile,
                    $"Battle unit file '{battlePath}' must contain exactly 640 bytes."));
            }
        }

        return names;
    }

    private static void ValidateBattleEvent(
        JsonElement eventElement,
        IReadOnlySet<string> battleNames,
        IReadOnlySet<string> eventNames,
        ICollection<QuestPackageIssue> issues)
    {
        if (!TryGetProperty(eventElement, "Name", out var eventNameElement)
            || eventNameElement.ValueKind != JsonValueKind.String)
        {
            issues.Add(new QuestPackageIssue(
                QuestPackageIssueCode.InvalidEvent,
                "Battle event must have a name."));
        }

        if (!TryGetProperty(eventElement, "Battle", out var battle)
            || battle.ValueKind != JsonValueKind.Object)
        {
            issues.Add(new QuestPackageIssue(
                QuestPackageIssueCode.InvalidEvent,
                "Battle event must contain a Battle object."));
            return;
        }

        var hasUnits = TryGetProperty(battle, "Units", out var units);
        var namedQuestBattle = hasUnits
            && units.ValueKind == JsonValueKind.String
            && battleNames.Contains(units.GetString() ?? "");
        var numberedGameBattle = hasUnits
            && units.ValueKind == JsonValueKind.Number
            && units.TryGetInt32(out var gameBattleNumber)
            && gameBattleNumber is >= 1 and <= short.MaxValue;
        if (!namedQuestBattle && !numberedGameBattle)
        {
            issues.Add(new QuestPackageIssue(
                QuestPackageIssueCode.UnresolvedEventReference,
                "Battle event Units must name a quest battle or a valid game battle number."));
        }

        foreach (var propertyName in new[] { "Start", "Won", "Lost" })
        {
            if (!TryGetProperty(battle, propertyName, out var reference)
                || reference.ValueKind == JsonValueKind.String && string.IsNullOrWhiteSpace(reference.GetString()))
            {
                if (propertyName == "Won")
                {
                    issues.Add(new QuestPackageIssue(
                        QuestPackageIssueCode.InvalidEvent,
                        "Battle event must name its Won event."));
                }

                continue;
            }

            if (reference.ValueKind != JsonValueKind.String
                || !eventNames.Contains(reference.GetString() ?? ""))
            {
                issues.Add(new QuestPackageIssue(
                    QuestPackageIssueCode.UnresolvedEventReference,
                    $"Battle event {propertyName} reference does not name a quest event."));
            }
        }

        var hasProtect = TryGetProperty(battle, "Protect", out var protect);
        var hasLost = TryGetProperty(battle, "Lost", out var lost);
        if (hasProtect
            && (protect.ValueKind != JsonValueKind.Number
                || !protect.TryGetInt32(out var protectedUnit)
                || protectedUnit is < 1 or > 16))
        {
            issues.Add(new QuestPackageIssue(
                QuestPackageIssueCode.InvalidEvent,
                "Battle Protect must name one of its 16 unit slots."));
        }

        if (hasProtect && (!hasLost
            || lost.ValueKind != JsonValueKind.String
            || string.IsNullOrWhiteSpace(lost.GetString())))
        {
            issues.Add(new QuestPackageIssue(
                QuestPackageIssueCode.InvalidEvent,
                "A battle with Protect must name a Lost event."));
        }

        if (!hasProtect && hasLost)
        {
            issues.Add(new QuestPackageIssue(
                QuestPackageIssueCode.InvalidEvent,
                "Battle Lost is valid only when Protect names a unit."));
        }

        ValidateBattleDeployAreas(battle, issues);
    }

    private static void ValidateBattleDeployAreas(
        JsonElement battle,
        ICollection<QuestPackageIssue> issues)
    {
        if (!TryGetProperty(battle, "Deploy", out var deploy))
        {
            return;
        }

        if (deploy.ValueKind != JsonValueKind.Array
            || deploy.GetArrayLength() is < 1 or > 2)
        {
            issues.Add(new QuestPackageIssue(
                QuestPackageIssueCode.InvalidEvent,
                "Battle Deploy must contain one or two deploy areas."));
            return;
        }

        foreach (var area in deploy.EnumerateArray())
        {
            if (area.ValueKind != JsonValueKind.Object
                || !TryGetProperty(area, "Squares", out var squares)
                || squares.ValueKind != JsonValueKind.Array
                || squares.GetArrayLength() is < 1 or > 25
                || !TryGetProperty(area, "Units", out var units)
                || units.ValueKind != JsonValueKind.Number
                || !units.TryGetInt32(out var unitCount)
                || unitCount is < 1 or > 5
                || unitCount > squares.GetArrayLength()
                || !TryGetProperty(area, "Facing", out var facing)
                || facing.ValueKind != JsonValueKind.String
                || facing.GetString() is not ("South" or "West" or "North" or "East")
                || (TryGetProperty(area, "Upper", out var upper) && upper.ValueKind is not (JsonValueKind.True or JsonValueKind.False)))
            {
                issues.Add(new QuestPackageIssue(
                    QuestPackageIssueCode.InvalidEvent,
                    "Each Battle Deploy area must have valid Squares, Units, Facing, and optional Upper fields."));
                continue;
            }

            var coordinates = new HashSet<(int X, int Y)>();
            var validSquares = true;
            var minX = int.MaxValue;
            var maxX = int.MinValue;
            var minY = int.MaxValue;
            var maxY = int.MinValue;
            foreach (var square in squares.EnumerateArray())
            {
                if (square.ValueKind != JsonValueKind.Array
                    || square.GetArrayLength() != 2
                    || square[0].ValueKind != JsonValueKind.Number
                    || !square[0].TryGetInt32(out var x)
                    || x is < 0 or > byte.MaxValue
                    || square[1].ValueKind != JsonValueKind.Number
                    || !square[1].TryGetInt32(out var y)
                    || y is < 0 or > byte.MaxValue
                    || !coordinates.Add((x, y)))
                {
                    validSquares = false;
                    break;
                }

                minX = Math.Min(minX, x);
                maxX = Math.Max(maxX, x);
                minY = Math.Min(minY, y);
                maxY = Math.Max(maxY, y);
            }

            if (!validSquares || maxX - minX > 4 || maxY - minY > 4)
            {
                issues.Add(new QuestPackageIssue(
                    QuestPackageIssueCode.InvalidEvent,
                    "Battle Deploy Squares must be distinct integer map coordinates within a 5-by-5 footprint."));
            }
        }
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
