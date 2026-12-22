using System;
using BenchmarkDotNet.Attributes;
using Dijkstra;

namespace Benchmarks
{
    [MemoryDiagnoser]
    [ShortRunJob]
    public class DijkstraBenchmarks
    {
        [Params(100, 300, 1000)]
        public int N;

        private int[] _from = Array.Empty<int>();
        private int[] _to = Array.Empty<int>();
        private long[] _weight = Array.Empty<long>();
        private DijGraph _graph = null!;
        private int _s;
        private int _t;

        [GlobalSetup]
        public void Setup()
        {
            var rnd = new Random(42);
            int m = N * 8;
            _from = new int[m];
            _to = new int[m];
            _weight = new long[m];

            for (int i = 0; i < m; i++)
            {
                _from[i] = rnd.Next(N);
                _to[i] = rnd.Next(N);
                _weight[i] = rnd.Next(0, 101); 
            }

            _s = 0;
            _t = N - 1;

            _graph = new DijGraph();
            _graph.Init(N);
            for (int i = 0; i < m; i++)
                _graph.AddEdge(_from[i], _to[i], _weight[i]);
        }

        [Benchmark]
        public DijGraph BuildGraph()
        {
            var g = new DijGraph();
            g.Init(N);
            for (int i = 0; i < _from.Length; i++)
                g.AddEdge(_from[i], _to[i], _weight[i]);
            return g;
        }

        [Benchmark]
        public long RunDijkstra()
        {
            long[] dist = new long[N];
            int[] prev = new int[N];
            DijkstraCore.Run(_graph, _s, dist, prev);
            return dist[_t];
        }
    }
}