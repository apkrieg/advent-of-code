#!/usr/bin/env -S dotnet --

var ids = File
    .ReadAllText("./input.txt")
    .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    .Select(int.Parse)
    .GroupBy(x => x)
    .OrderByDescending(x => x.Count())
    .ToArray();

if (ids.Length < 3)
{
    Console.WriteLine("Not enough data.");
    return;
}

var part1 = ids[..3].Aggregate(1, (acc, x) => acc * x.Key);
var part2 = ids[^3..].Aggregate(1, (acc, x) => acc * x.Key);

File.WriteAllLines("./output.txt", [
    $"Part 1: {part1}",
    $"Part 2: {part2}"
]);
