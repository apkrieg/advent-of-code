#!/usr/bin/env -S dotnet --

using System.Collections.Immutable;

var forest = File
    .ReadAllText("input.txt")
    .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    .Index()
    .ToImmutableSortedDictionary(x => x.Index, x => GetAllIndexesOf(x.Item, '#').ToImmutableSortedSet());

var part1 = GetSquareCount(false);
var part2 = GetSquareCount(true);

File.WriteAllLines("./output.txt", [
    $"Part 1: {part1}",
    $"Part 2: {part2}"
]);

return;

int GetSquareCount(bool includeSkews)
{
    var count = 0;

    foreach (var (rowIdx, (firstCornerXCoord, row)) in forest.Index())
    {
        for (var colIdx = 0; colIdx < row.Count; colIdx++)
        {
            var firstCornerYCoord = row[colIdx];

            var secondCorners = row.Skip(colIdx + 1).Select(x => (firstCorderXCoord: firstCornerXCoord, x));

            if (includeSkews)
            {
                var forwardOnlySkewed = forest
                    .Skip(rowIdx + 1)
                    .Select(x => (x.Key, x.Value))
                    .SelectMany(x => x.Item2, (x, y) => (x.Key, y))
                    .Where(x => x.Item2 > firstCornerYCoord);

                secondCorners = secondCorners.Concat(forwardOnlySkewed);
            }

            foreach (var second in secondCorners)
            {
                var dx = second.Item1 - firstCornerXCoord;
                var dy = second.Item2 - firstCornerYCoord;

                var thirdCornerXCoord = firstCornerXCoord + dy;
                var thirdCornerYCoord = firstCornerYCoord - dx;

                if (!forest.TryGetValue(thirdCornerXCoord, out var tx) || !tx.Contains(thirdCornerYCoord)) continue;

                var fourthCornerXCoord = second.Item1 + dy;
                var fourthCornerYCoord = second.Item2 - dx;

                if (!forest.TryGetValue(fourthCornerXCoord, out var ty) || !ty.Contains(fourthCornerYCoord)) continue;

                count++;
            }
        }
    }

    return count;
}

static IEnumerable<int> GetAllIndexesOf(string text, char target)
{
    var index = text.IndexOf(target);
    while (index != -1)
    {
        yield return index;
        index = text.IndexOf(target, index + 1);
    }
}
