using System;

namespace Dijkstra
{
    public enum DijStatus
    {
        Ok = 0,
        NullArg,
        BadN,
        VertexOutOfRange,
        WeightOutOfRange,
        OutOfMemory
    }

    public class DijException(string message) : Exception(message);

    public sealed class DijGraph : IDisposable
    {
        public int N { get; private set; }
        internal long[]? W { get; private set; } 

        public const long MaxWeight = 1_000_000L;
        public const int MaxN = 1000;

        public DijStatus Init(int n)
        {
            if (n is < 1 or > MaxN) return DijStatus.BadN;

            N = n;
            W = new long[(long)n * n];
            Array.Fill(W, -1L);
            return DijStatus.Ok;
        }

        public void Dispose()
        {
            W = null;
            N = 0;
        }

        public DijStatus AddEdge(int u, int v, long w)
        {
            if (W is null) return DijStatus.NullArg;

            DijStatus st = ValidateEdge(u, v, w);
            if (st != DijStatus.Ok) return st;
            if (u == v) return DijStatus.Ok; 

            long idx = (long)u * N + v;
            if (W[idx] == -1 || w < W[idx]) W[idx] = w; 
            return DijStatus.Ok;
        }

        public void AddEdgeOrThrow(int u, int v, long w)
        {
            if (W is null) throw new DijException("graph not initialized");

            DijStatus st = ValidateEdge(u, v, w);
            switch (st)
            {
                case DijStatus.VertexOutOfRange:
                    throw new DijException("vertex out of range");
                case DijStatus.WeightOutOfRange:
                    throw new DijException(w < 0 ? "negative weight" : "weight out of range");
            }

            if (u == v) return;
            long idx = (long)u * N + v;
            if (W[idx] == -1 || w < W[idx]) W[idx] = w;
        }

        private DijStatus ValidateEdge(int u, int v, long w)
        {
            if (u < 0 || u >= N || v < 0 || v >= N) return DijStatus.VertexOutOfRange;
            if (w is < 0 or > MaxWeight) return DijStatus.WeightOutOfRange;
            return DijStatus.Ok;
        }
    }

    public static class DijkstraCore
    {
        public const long Inf = long.MaxValue;

        public static DijStatus Run(DijGraph g, int s, long[] dist, int[] prev)
        {
            ArgumentNullException.ThrowIfNull(g);
            if (g.W is null || dist is null) return DijStatus.NullArg;

            int n = g.N;
            if (s is < 0 || s >= n) return DijStatus.VertexOutOfRange; 
            if (dist.Length < n) return DijStatus.NullArg;

            Span<bool> used = n <= 1024 ? stackalloc bool[n] : new bool[n];
            used.Clear();

            dist.AsSpan(0, n).Fill(Inf);
            if (prev is not null && prev.Length >= n) prev.AsSpan(0, n).Fill(-1);
            dist[s] = 0;

            long[] w = g.W; 

            for (int iter = 0; iter < n; iter++)
            {
                int best = -1;
                long bestd = Inf;

                for (int i = 0; i < n; i++)
                {
                    if (!used[i] && dist[i] < bestd)
                    {
                        bestd = dist[i];
                        best = i;
                    }
                }
                if (best < 0 || bestd == Inf) break;

                used[best] = true;

                long rowBase = (long)best * n;
                ReadOnlySpan<long> row = w.AsSpan((int)rowBase, n);
                for (int i = 0; i < n; i++)
                {
                    long wv = row[i];
                    if (wv == -1 || used[i]) continue;
                    if (dist[best] > Inf - wv) continue; 
                    long nd = dist[best] + wv;
                    if (nd < dist[i]) 
                    {
                        dist[i] = nd;
                        if (prev is not null && i < prev.Length) prev[i] = best;
                    }
                }
            }
            return DijStatus.Ok;
        }

        public static int Path(int[] prev, int n, int s, int t, int[] path)
        {
            ArgumentNullException.ThrowIfNull(prev);
            ArgumentNullException.ThrowIfNull(path);

            if (n is < 1 || s < 0 || s >= n || t < 0 || t >= n) return 0;

            if (s == t)
            {
                if (path.Length < 1) return 0;
                path[0] = s;
                return 1;
            }

            int len = 0, cur = t;
            while (cur != -1 && cur != s)
            {
                len++;
                if (len > n) return 0; 
                cur = prev[cur];
            }
            if (cur != s) return 0; 

            len = 0;
            cur = t;
            while (cur != s)
            {
                path[len++] = cur;
                cur = prev[cur];
            }
            path[len++] = s;

            for (int i = 0; i < len / 2; i++)
            {
                int tmp = path[i];
                path[i] = path[len - 1 - i];
                path[len - 1 - i] = tmp;
            }
            return len;
        }
    }
}