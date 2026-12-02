#!/usr/bin/env -S dotnet --

using System.Text;

const string commonOrder = "roygbv";
const string maxDistanceOrder = "rvbgyo";

var input = File.ReadAllText("./input.txt");

var part1 = GetTotalDistance(input);
var part2 = GetTotalDistance(MaximizeDistance(input));

File.WriteAllLines("./output.txt", [
    $"Part 1: {part1}",
    $"Part 2: {part2}"
]);

return;

int GetTotalDistance(string program)
{
    var totalDistance = 0;
    var currentWaypoint = 0;

    foreach (var i in program)
    {
        var destination = commonOrder.IndexOf(i);
        if (destination == -1) continue;

        if (currentWaypoint < destination)
        {
            totalDistance += destination - currentWaypoint;
            currentWaypoint = destination;
            continue;
        }

        totalDistance += 6 - currentWaypoint + destination;
        currentWaypoint = destination;
    }

    return totalDistance;
}

string MaximizeDistance(string program)
{
    var builder = new StringBuilder();

    var counts = program
        .CountBy(x => x)
        .ToDictionary();

    foreach (var w in maxDistanceOrder)
    {
        if (counts.TryGetValue(w, out var count))
        {
            builder.Append(w, count);
        }
    }

    return builder.ToString();
}
