#!/usr/bin/env -S dotnet --

var barcodes = File
    .ReadAllText("./input.txt")
    .Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

var part1 = barcodes.Sum(GetMinInstructionLength);
var part2 = GetMinInstructionLength(string.Concat(barcodes));

File.WriteAllLines("./output.txt", [
    $"Part 1: {part1}",
    $"Part 2: {part2}"
]);

return;

int GetMinInstructionLength(string input)
{
    var instructions = new char[input.Length];

    folder: for (var foldLen = 1; foldLen <= input.Length; foldLen++)
    {
        Array.Fill(instructions, ' ');
        var chunks = input.Chunk(foldLen);

        foreach (var chunk in chunks)
        {
            for (var i = 0; i < chunk.Length; i++)
            {
                if (instructions[i] is ' ' or '?')
                {
                    instructions[i] = chunk[i];
                }
                else if (chunk[i] == '?')
                {
                }
                else if (instructions[i] != chunk[i]) continue folder;
            }
        }

        return foldLen;
    }

    return 0;
}
