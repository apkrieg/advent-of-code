#!/usr/bin/env -S dotnet --

var buttons = File.ReadAllText("./input.txt")
    .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    .Select(ParseButton)
    .ToArray();

var part1 = Foo(3);
var part2 = Foo();

File.WriteAllLines("./output.txt", [
    $"Part 1: {part1}",
    $"Part 2: {part2}"
]);

return;

int Foo(int maxPresses = int.MaxValue)
{
    var distinct = new HashSet<string>();
    var except = new HashSet<string> { "0" };

    for (var pressCount = 0; pressCount < maxPresses; pressCount++)
    {
        except = [.. except
            .SelectMany(_ => buttons, (value, button) =>
            {
                var tmp = button(value);
                return tmp.Length > 4 ? value : tmp;
            })
            .Except(distinct)
        ];

        if (except.Count == 0) break;

        distinct.UnionWith(except);
    }

    return distinct.Sum(int.Parse);
}

static Func<string, string> ParseButton(string input)
{
    input = input[1..^1];

    if (input == "oct")
    {
        return x => Convert.ToString(int.Parse(x), 8);
    }

    if (input == "bksp")
    {
        return x =>
        {
            var tmp = x[..^1];
            return tmp.Length == 0 ? "0" : tmp;
        };
    }

    if (input.StartsWith('*'))
    {
        return x => (int.Parse(x) * int.Parse(input[1..])).ToString();
    }

    if (input.StartsWith('/'))
    {
        return x => (int.Parse(x) / int.Parse(input[1..])).ToString();
    }

    if (input.Contains("->"))
    {
        var parts = input.Split("->");
        return x => x.Replace(parts[0], parts[1]);
    }

    return x => x == "0" ? input : x + input;
}
