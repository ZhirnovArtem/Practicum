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

    /// <summary>Исключения ядра с текстами из ТЗ.</summary>
    public class DijException : Exception
    {
        public DijException(string message) : base(message) { }
    }

    /// <summary>Граф: матрица смежности n×n в одном блоке памяти.</summary>
    public sealed class DijGraph : IDisposable
    {
        public int N { get; private set; }
        internal long[] W { get; private set; } // W[u*N + v], -1 = нет ребра

        public const long MaxWeight = 1_000_000L;
        public const int MaxN = 1000;

        public DijStatus Init(int n)
        {
            if (n < 1 || n > MaxN) return DijStatus.BadN;

            N = n;
            W = new long[(long)n * n];
            for (int i = 0; i < W.Length; i++) W[i] = -1;
            return DijStatus.Ok;
        }

        public void Dispose()
        {
            W = null;
            N = 0;
        }

        public DijStatus AddEdge(int u, int v, long w)
        {
            if (W == null) return DijStatus.NullArg;
            if (u < 0 || u >= N || v < 0 || v >= N) return DijStatus.VertexOutOfRange;
            if (w < 0 || w > MaxWeight) return DijStatus.WeightOutOfRange;

            if (u == v) return DijStatus.Ok; // петли игнорируются

            long idx = (long)u * N + v;
            if (W[idx] == -1 || w < W[idx]) W[idx] = w; // кратные: минимальное
            return DijStatus.Ok;
        }

        /// <summary>Добавить ребро или бросить исключение с текстом из ТЗ.</summary>
        public void AddEdgeOrThrow(int u, int v, long w)
        {
            if (W == null) throw new DijException("graph not initialized");
            if (u < 0 || u >= N || v < 0 || v >= N)
                throw new DijException("vertex out of range");
            if (w < 0)
                throw new DijException("negative weight");
            if (w > MaxWeight)
                throw new DijException("weight out of range");

            if (u == v) return;
            long idx = (long)u * N + v;
            if (W[idx] == -1 || w < W[idx]) W[idx] = w;
        }
    }

    public static class DijkstraCore
    {
        public const long Inf = long.MaxValue;

        /// <summary>Алгоритм Дейкстры O(n²) без кучи.</summary>
        public static DijStatus Run(DijGraph g, int s, long[] dist, int[] prev)
        {
            if (g == null || g.W == null || dist == null) return DijStatus.NullArg;
            int n = g.N;
            if (s < 0 || s >= n) return DijStatus.VertexOutOfRange;
            if (dist.Length < n) return DijStatus.NullArg;

            bool[] used = new bool[n];
            for (int i = 0; i < n; i++)
            {
                dist[i] = Inf;
                if (prev != null && i < prev.Length) prev[i] = -1;
                used[i] = false;
            }
            dist[s] = 0;

            for (int iter = 0; iter < n; iter++)
            {
                int best = -1;
                long bestd = Inf;

                // выбор: минимальный dist, при равенстве — меньший номер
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
                for (int i = 0; i < n; i++)
                {
                    long wv = g.W[rowBase + i];
                    if (wv == -1 || used[i]) continue;
                    if (dist[best] > Inf - wv) continue; // защита от переполнения
                    long nd = dist[best] + wv;
                    if (nd < dist[i]) // строгое <
                    {
                        dist[i] = nd;
                        if (prev != null && i < prev.Length) prev[i] = best;
                    }
                }
            }
            return DijStatus.Ok;
        }

        /// <summary>Восстановление пути s → t. Возвращает длину или 0.</summary>
        public static int Path(int[] prev, int n, int s, int t, int[] path)
        {
            if (prev == null || path == null) return 0;
            if (n < 1 || s < 0 || s >= n || t < 0 || t >= n) return 0;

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
                if (len > n) return 0; // защита от цикла
                cur = prev[cur];
            }
            if (cur != s) return 0; // недостижима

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