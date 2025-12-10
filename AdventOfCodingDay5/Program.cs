using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;

class Program
{
    static void Main(string[] args)
    {
        //string input = @"3-5
        //10-14
        //16-20
        //12-18

        //1 5 8 11 17 32";

        string input = File.ReadAllText("input.txt");
        int part1 = Day5.CountFreshIds(input);
        long part2 = Day5.CountTotalFreshIds(input);
        Console.WriteLine($"Frische IDs: {part1}");
        Console.WriteLine(($"gesamtzahl frischer IDs = {part2}"));
    }
}

public class Day5
{
    public record Range(long Start, long End);

    public static int CountFreshIds(string input)
    {
        // Split in ranges by ids by blank lines 
        var parts = input.Split(new string[] { "\r\n\r\n", "\n\n" }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2) throw new ArgumentException("Input must contain ranges , blank line, then IDs.");

        var ranges = ParseRanges(parts[0]);
        var merged = MergeRanges(ranges);

        var ids = ParseIds(parts[1]);
        int freshCount = 0;

        foreach (var id in ids)
        {
            if (IsFresh(id, merged)) freshCount++;
        }
        return freshCount;
    }

    private static List<Range> ParseRanges(string text)
    {
        var list = new List<Range>();
        foreach (var token in Tokenize(text))
        {
            var dashIdx = token.IndexOf('-');
            if (dashIdx < 0) throw new ArgumentException($"Invalid range: {token}");
            var start = long.Parse(token.Substring(0, dashIdx));
            var end = long.Parse(token.Substring(dashIdx + 1));
            if (end < start) throw new ArgumentException(($"Range end < start: {token}"));
            list.Add(new Range(start, end));
        }
        return list;
    }

    private static List<long> ParseIds(string text)
    {
        var ids = new List<long>();
        foreach (var token in Tokenize(text))
        {
            ids.Add(long.Parse(token));
        }
        return ids;
    }

    private static IEnumerable<string> Tokenize(string text)
    {
        // Accept whitespace or new lines sepereted tokens
        return text.Split(new char[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
    }

    private static List<Range> MergeRanges(List<Range> ranges)
    {
        if (ranges.Count == 0) return new List<Range>();
        var sorted = ranges.OrderBy(r => r.Start).ThenBy(r => r.End).ToList();
        var merged = new List<Range>();
        var cur = sorted[0];

        for (int i = 1; i < sorted.Count; i++)
        {
            var r = sorted[i];
            // Overlap or adjcency: [a,b] merges with [c,d] if c <= b+1
            if (r.Start <= cur.End + 1)
            {
                cur = new Range(cur.Start, Math.Max(cur.End, r.End));
            }
            else
            {
                merged.Add(cur);
                cur = r;
            }
        }
        merged.Add(cur);
        return merged;
    }

    private static bool IsFresh(long id, List<Range> merged)
    {
        // binary search over non overlapping sorted ranges 
        int lo = 0, hi = merged.Count - 1;
        while (lo <= hi)
        {
            int mid = lo + (hi - lo) / 2;
            var r = merged[mid];
            if (id < r.Start) hi = mid - 1;
            else if (id > r.End) lo = mid + 1;
            else return true;  // inside [Start, End]
        }
        return false;
    }

    // part2
    public static long CountTotalFreshIds(string input)
    {
        // take the first half (Ranges)
        var parts = input.Split(new string[] { "\r\n\r\n", "\n\n" }, StringSplitOptions.RemoveEmptyEntries);
        var ranges = ParseRanges(parts[0]);
        var merged = MergeRanges(ranges);

        long total = 0;
        foreach (var r in merged)
        {
            total += (r.End - r.Start + 1);
        }
        return total;
    }
}
