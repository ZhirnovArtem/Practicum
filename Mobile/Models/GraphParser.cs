using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Dijkstra;

namespace Mobile.Models;

public static class GraphParser
{
    public sealed record ParseResult(int N, int M, int S, int T, List<(int u, int v, long w)> Edges);

    public static ParseResult Parse(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new FormatException("bad header");

        var lines = text
            .Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.Trim())
            .Where(l => l.Length > 0)
            .ToArray();

        if (lines.Length == 0) throw new FormatException("bad header");

        var ht = lines[0].Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        if (ht.Length != 4 ||
            !int.TryParse(ht[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) ||
            !int.TryParse(ht[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int m) ||
            !int.TryParse(ht[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int s) ||
            !int.TryParse(ht[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out int t) ||
            n < 1 || n > DijGraph.MaxN || m < 0 ||
            s < 1 || s > n || t < 1 || t > n)
            throw new FormatException("bad header");

        if (lines.Length - 1 < m)
            throw new FormatException("not enough edges");

        var edges = new List<(int, int, long)>(m);
        for (int k = 1; k <= m; k++)
        {
            var et = lines[k].Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (et.Length < 3) throw new FormatException("not enough edges");

            if (!int.TryParse(et[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int u) ||
                !int.TryParse(et[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int v) ||
                !long.TryParse(et[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out long w))
                throw new FormatException($"bad number in edge {k}");

            if (u < 1 || u > n || v < 1 || v > n)
                throw new FormatException($"vertex out of range in edge {k}");
            if (w < 0)
                throw new FormatException($"negative weight in edge {k}");
            if (w > DijGraph.MaxWeight)
                throw new FormatException($"weight out of range in edge {k}");

            edges.Add((u, v, w));
        }

        return new ParseResult(n, m, s, t, edges);
    }
}