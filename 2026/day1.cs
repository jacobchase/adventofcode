using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

string filePath = "2026/day1.txt";

string content = File.ReadAllText(filePath);

int[] input = Array.ConvertAll(
    content.Split('\n'),
    int.Parse
);
//Part 1 Solution
int[] getMostCommon(int[] input)
{
    var counts = new Dictionary<int, int>();
    foreach (int num in input)
    {
        if (counts.TryGetValue(num, out int currentCount))
        {
            counts[num] = currentCount + 1;
        }
        else
        {
            counts[num] = 1;
        }
    }
    int[] mostCommon = counts
            .OrderByDescending(x => x.Value)
            .Take(3)
            .Select(x => x.Key)
            .ToArray();

    return mostCommon;
}

int[] result = getMostCommon(input);
int product = 1;

foreach (int num in result)
{
    product *= num;
}

Console.WriteLine(product);

//Part 2 Solution

int[] getLeastCommon(int[] input)
{
    var counts = new Dictionary<int, int>();
    foreach (int num in input)
    {
        if (counts.TryGetValue(num, out int currentCount))
        {
            counts[num] = currentCount + 1;
        }
        else
        {
            counts[num] = 1;
        }
    }
    int[] leastCommon = counts
            .OrderBy(x => x.Value)
            .Take(3)
            .Select(x => x.Key)
            .ToArray();

    return leastCommon;
}

int[] result2 = getLeastCommon(input);
int product2 = 1;

foreach (int num in result2)
{
    product2 *= num;
}

Console.WriteLine(product2);