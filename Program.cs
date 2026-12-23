using System.Text.Json;

try
{
    if (args.Length != 1) throw new ArgumentException("Pass one JSON input file");
    using var data = JsonDocument.Parse(File.ReadAllText(args[0]));
    CheckFields(data.RootElement);
    Console.WriteLine(JsonSerializer.Serialize(Analyze(data.RootElement)));
    return 0;
}
catch (Exception error) when (error is IOException or JsonException or FormatException
                               or ArgumentException or InvalidOperationException
                               or KeyNotFoundException or OverflowException)
{
    Console.Error.WriteLine(error.Message);
    return 2;
}

static void CheckFields(JsonElement node)
{
    if (node.ValueKind == JsonValueKind.Array)
    {
        foreach (var item in node.EnumerateArray()) CheckFields(item);
    }
    else if (node.ValueKind == JsonValueKind.Object)
    {
        var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var field in node.EnumerateObject())
        {
            if (!keys.Add(field.Name)) throw new ArgumentException($"Duplicate field: {field.Name}");
            CheckFields(field.Value);
        }
    }
}

static object Analyze(JsonElement data)
{
    static double[] Coordinates(JsonElement element)
    {
        double[] values = element.EnumerateArray().Select(value => value.GetDouble()).ToArray();
        if (values.Length != 2 || values.Any(value => !double.IsFinite(value) || value < 0 || value > 10_000))
            throw new ArgumentException("Supply two millimetre coordinates between zero and 10000");
        return values;
    }
    double[] frame = Coordinates(data.GetProperty("frame"));
    double[] target = Coordinates(data.GetProperty("target"));
    var setups = new List<(string Name, double Reach, double Stack, double Error)>();
    var names = new HashSet<string>();
    foreach (var setup in data.GetProperty("setups").EnumerateArray())
    {
        string name = setup.GetProperty("name").GetString() ?? "";
        double stem = setup.GetProperty("stem").GetDouble();
        double angle = setup.GetProperty("angle").GetDouble();
        double spacers = setup.GetProperty("spacers").GetDouble();
        if (string.IsNullOrWhiteSpace(name) || !names.Add(name) || !(stem > 0 && stem <= 1000) ||
            !(spacers >= 0 && spacers <= 1000) || !(angle >= -90 && angle <= 90))
            throw new ArgumentException("Each setup needs a unique name, valid length, angle and spacer height");
        double radians = angle * Math.PI / 180;
        double reach = frame[0] + stem * Math.Cos(radians);
        double stack = frame[1] + spacers + stem * Math.Sin(radians);
        double error = Math.Sqrt(Math.Pow(reach - target[0], 2) + Math.Pow(stack - target[1], 2));
        setups.Add((name, reach, stack, error));
    }
    if (setups.Count == 0) throw new ArgumentException("Supply at least one setup");
    return new { offsets = setups.Select(s => new { name = s.Name, reach = Math.Round(s.Reach - target[0], 2), stack = Math.Round(s.Stack - target[1], 2) }),
        closest = setups.MinBy(setup => setup.Error).Name,
        setups = setups.Select(setup => new { name = setup.Name, reach = Math.Round(setup.Reach, 2),
            stack = Math.Round(setup.Stack, 2), error = Math.Round(setup.Error, 2) }) };
}
