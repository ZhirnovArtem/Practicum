using System;
using System.Globalization;
using System.IO;
using Dijkstra;

namespace Dijkstra
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            return Run(args, Console.Out);
        }

        internal static int Run(string[] args, TextWriter output)
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            if (args is [])
            {
                output.WriteLine("USAGE: dijkstra <file>");
                return 2;
            }

            string pathFile = args[0];
            string[] lines;
            try
            {
                lines = File.ReadAllLines(pathFile);
            }
            catch
            {
                output.WriteLine("ERROR: cannot read file");
                return 1;
            }

            int lineIdx = 0;
            string? ReadNonEmpty()
            {
                while (lineIdx < lines.Length)
                {
                    string s = lines[lineIdx++];
                    if (s.Trim().Length > 0) return s;
                }
                return null;
            }

            string? header = ReadNonEmpty();
            if (header is null)
            {
                output.WriteLine("ERROR: bad header");
                return 1;
            }

            string[] ht = header.Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries);
            if (ht is not [var nStr, var mStr, var sStr, var tStr] ||
                !int.TryParse(nStr, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) ||
                !int.TryParse(mStr, NumberStyles.Integer, CultureInfo.InvariantCulture, out int m) ||
                !int.TryParse(sStr, NumberStyles.Integer, CultureInfo.InvariantCulture, out int s) ||
                !int.TryParse(tStr, NumberStyles.Integer, CultureInfo.InvariantCulture, out int t) ||
                n is < 1 or > DijGraph.MaxN || m < 0 ||
                s is < 1 or > int.MaxValue || s > n ||
                t is < 1 || t > n)
            {
                output.WriteLine("ERROR: bad header");
                return 1;
            }

            var g = new DijGraph();
            if (g.Init(n) != DijStatus.Ok)
            {
                output.WriteLine("ERROR: memory allocation failed");
                return 1;
            }

            try
            {
                for (int k = 1; k <= m; k++)
                {
                    string? line = ReadNonEmpty();
                    if (line is null)
                    {
                        output.WriteLine("ERROR: not enough edges");
                        return 1;
                    }

                    string[] et = line.Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries);
                    if (et.Length < 3)
                    {
                        output.WriteLine("ERROR: not enough edges");
                        return 1;
                    }

                    if (!int.TryParse(et[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int u) ||
                        !int.TryParse(et[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int v) ||
                        !long.TryParse(et[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out long w))
                    {
                        output.WriteLine($"ERROR: bad number in edge {k}");
                        return 1;
                    }

                    if (u is < 1 or > int.MaxValue || u > n ||
                        v is < 1 or > int.MaxValue || v > n)
                    {
                        output.WriteLine($"ERROR: vertex out of range in edge {k}");
                        return 1;
                    }

                    if (w is < 0)
                    {
                        output.WriteLine($"ERROR: negative weight in edge {k}");
                        return 1;
                    }
                    if (w > DijGraph.MaxWeight)
                    {
                        output.WriteLine($"ERROR: weight out of range in edge {k}");
                        return 1;
                    }

                    g.AddEdge(u - 1, v - 1, w);
                }

                long[] dist = new long[n];
                int[] prev = new int[n];
                int[] p = new int[n];

                if (DijkstraCore.Run(g, s - 1, dist, prev) != DijStatus.Ok)
                {
                    output.WriteLine("ERROR: memory allocation failed");
                    return 1;
                }

                if (dist[t - 1] == DijkstraCore.Inf)
                {
                    output.WriteLine("distance: INF");
                    output.WriteLine("path: -");
                }
                else
                {
                    int len = DijkstraCore.Path(prev, n, s - 1, t - 1, p);
                    output.WriteLine($"distance: {dist[t - 1]}");
                    if (len <= 0)
                    {
                        output.WriteLine("path: -");
                    }
                    else
                    {
                        output.Write("path:");
                        for (int i = 0; i < len; i++) output.Write($" {p[i] + 1}");
                        output.WriteLine();
                    }
                }

                output.Write("all:");
                for (int i = 0; i < n; i++)
                {
                    if (dist[i] == DijkstraCore.Inf) output.Write(" INF");
                    else output.Write($" {dist[i]}");
                }
                output.WriteLine();

                return 0;
            }
            finally
            {
                g.Dispose();
            }
        }
    }
}