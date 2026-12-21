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

            if (args.Length < 1)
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
            catch (Exception ex)
            {
                output.WriteLine("ERROR: cannot read file");
                return 1;
            }

            int lineIdx = 0;
            string ReadNonEmpty()
            {
                while (lineIdx < lines.Length)
                {
                    string s = lines[lineIdx++];
                    if (s.Trim().Length > 0) return s;
                }
                return null;
            }

            string header = ReadNonEmpty();
            if (header == null)
            {
                output.WriteLine("ERROR: bad header");
                return 1;
            }

            string[] ht = header.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (ht.Length != 4 ||
                !int.TryParse(ht[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) ||
                !int.TryParse(ht[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int m) ||
                !int.TryParse(ht[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int s) ||
                !int.TryParse(ht[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out int t) ||
                n < 1 || n > DijGraph.MaxN || m < 0 ||
                s < 1 || s > n || t < 1 || t > n)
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
                    string line = ReadNonEmpty();
                    if (line == null)
                    {
                        output.WriteLine("ERROR: not enough edges");
                        return 1;
                    }

                    string[] et = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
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

                    if (u < 1 || u > n || v < 1 || v > n)
                    {
                        output.WriteLine($"ERROR: vertex out of range in edge {k}");
                        return 1;
                    }
                    if (w < 0)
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