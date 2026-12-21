using System;
using System.IO;
using System.Linq;
using Dijkstra;
using Xunit;

namespace PartA.Tests
{
    public class DijkstraTests
    {
        private static DijGraph BuildGraph(int n, params (int u, int v, long w)[] edges)
        {
            var g = new DijGraph();
            g.Init(n);
            foreach (var e in edges) g.AddEdge(e.u - 1, e.v - 1, e.w);
            return g;
        }

        [Fact]
        public void Run_ExampleFromSpec_ReturnsExpectedDistances()
        {
            var g = BuildGraph(5,
                (1, 2, 4), (1, 3, 1), (3, 2, 2), (2, 5, 4), (3, 4, 7), (4, 5, 1));
            long[] dist = new long[5];
            int[] prev = new int[5];

            var st = DijkstraCore.Run(g, 0, dist, prev);

            Assert.Equal(DijStatus.Ok, st);
            Assert.Equal(0, dist[0]);
            Assert.Equal(3, dist[1]);
            Assert.Equal(1, dist[2]);
            Assert.Equal(8, dist[3]);
            Assert.Equal(7, dist[4]);

            int[] path = new int[5];
            int len = DijkstraCore.Path(prev, 5, 0, 4, path);
            Assert.Equal(new[] { 0, 2, 1, 4 }, path.Take(len).ToArray());
        }

        [Fact]
        public void Run_SingleVertex_ReturnsZeroPath()
        {
            var g = BuildGraph(1);
            long[] dist = new long[1];
            int[] prev = new int[1];

            var st = DijkstraCore.Run(g, 0, dist, prev);

            Assert.Equal(DijStatus.Ok, st);
            Assert.Equal(0, dist[0]);
            int[] path = new int[1];
            int len = DijkstraCore.Path(prev, 1, 0, 0, path);
            Assert.Equal(1, len);
            Assert.Equal(0, path[0]);
        }

        [Fact]
        public void Run_UnreachableVertex_ReturnsInf()
        {
            var g = BuildGraph(2);
            long[] dist = new long[2];
            int[] prev = new int[2];

            DijkstraCore.Run(g, 0, dist, prev);

            Assert.Equal(0, dist[0]);
            Assert.Equal(DijkstraCore.Inf, dist[1]);
            int[] path = new int[2];
            Assert.Equal(0, DijkstraCore.Path(prev, 2, 0, 1, path));
        }

        [Fact]
        public void Run_EqualLengthPaths_ChoosesSmallerIndex()
        {
            var g = BuildGraph(4,
                (1, 2, 1), (1, 3, 1), (2, 4, 1), (3, 4, 1));
            long[] dist = new long[4];
            int[] prev = new int[4];

            DijkstraCore.Run(g, 0, dist, prev);

            Assert.Equal(2, dist[3]);
            Assert.Equal(1, prev[3]);
        }

        [Fact]
        public void Run_LaterEqualPath_DoesNotOverwritePrev()
        {
            var g = BuildGraph(3,
                (1, 2, 1), (2, 3, 1), (1, 3, 2));
            long[] dist = new long[3];
            int[] prev = new int[3];

            DijkstraCore.Run(g, 0, dist, prev);

            Assert.Equal(2, dist[2]);
            Assert.Equal(0, prev[2]);
        }

        [Fact]
        public void AddEdge_DuplicateEdges_KeepsMinimum()
        {
            var g = BuildGraph(2, (1, 2, 5), (1, 2, 3), (1, 2, 7));
            long[] dist = new long[2];
            int[] prev = new int[2];

            DijkstraCore.Run(g, 0, dist, prev);

            Assert.Equal(3, dist[1]);
        }

        [Fact]
        public void AddEdge_SelfLoop_Ignored()
        {
            var g = BuildGraph(1, (1, 1, 5));
            long[] dist = new long[1];
            int[] prev = new int[1];

            DijkstraCore.Run(g, 0, dist, prev);

            Assert.Equal(0, dist[0]);
        }

        [Fact]
        public void Run_ChainMaxWeights_NoOverflow()
        {
            const int n = 1000;
            var g = new DijGraph();
            g.Init(n);
            for (int i = 0; i < n - 1; i++)
                g.AddEdge(i, i + 1, 1_000_000L);

            long[] dist = new long[n];
            int[] prev = new int[n];

            var st = DijkstraCore.Run(g, 0, dist, prev);

            Assert.Equal(DijStatus.Ok, st);
            Assert.Equal(999L * 1_000_000L, dist[n - 1]);
        }

        [Fact]
        public void Run_BadHeader_ReturnsError()
        {
            var tmp = Path.GetTempFileName();
            try
            {
                File.WriteAllText(tmp, "abc\n");
                var sw = new StringWriter { NewLine = "\n" };

                int code = Program.Run(new[] { tmp }, sw);

                Assert.Equal(1, code);
                Assert.StartsWith("ERROR: bad header", sw.ToString());
            }
            finally
            {
                File.Delete(tmp);
            }
        }

        [Fact]
        public void AddEdge_VertexOutOfRange_Throws()
        {
            var g = new DijGraph();
            g.Init(3);
            var ex = Assert.Throws<DijException>(() => g.AddEdgeOrThrow(0, 5, 1));
            Assert.Contains("vertex out of range", ex.Message);
        }

        [Fact]
        public void AddEdge_NegativeWeight_Throws()
        {
            var g = new DijGraph();
            g.Init(2);
            var ex = Assert.Throws<DijException>(() => g.AddEdgeOrThrow(0, 1, -1));
            Assert.Contains("negative weight", ex.Message);
        }

        [Fact]
        public void AddEdge_WeightTooLarge_Throws()
        {
            var g = new DijGraph();
            g.Init(2);
            var ex = Assert.Throws<DijException>(() => g.AddEdgeOrThrow(0, 1, 1_000_001));
            Assert.Contains("weight out of range", ex.Message);
        }

        [Fact]
        public void Run_NotEnoughEdges_ReturnsError()
        {
            var tmp = Path.GetTempFileName();
            try
            {
                File.WriteAllText(tmp, "3 2 1 3\n1 2 1\n");
                var sw = new StringWriter { NewLine = "\n" };

                int code = Program.Run(new[] { tmp }, sw);

                Assert.Equal(1, code);
                Assert.StartsWith("ERROR: not enough edges", sw.ToString());
            }
            finally
            {
                File.Delete(tmp);
            }
        }

        [Fact]
        public void Run_ZeroWeight_ReturnsZeroDistance()
        {
            var g = BuildGraph(2, (1, 2, 0));
            long[] dist = new long[2];
            int[] prev = new int[2];

            DijkstraCore.Run(g, 0, dist, prev);

            Assert.Equal(0, dist[1]);
            int[] path = new int[2];
            int len = DijkstraCore.Path(prev, 2, 0, 1, path);
            Assert.Equal(new[] { 0, 1 }, path.Take(len).ToArray());
        }

        [Fact]
        public void Run_StartEqualsTarget_ReturnsSingleVertexPath()
        {
            var g = BuildGraph(3, (1, 2, 1), (2, 3, 1));
            long[] dist = new long[3];
            int[] prev = new int[3];

            DijkstraCore.Run(g, 1, dist, prev);
            int[] path = new int[3];
            int len = DijkstraCore.Path(prev, 3, 1, 1, path);

            Assert.Equal(1, len);
            Assert.Equal(1, path[0]);
        }

        [Theory]
        [InlineData(0, 0)]
        [InlineData(1, 1)]
        [InlineData(1000000, 1000000)]
        public void Run_VariousWeights_ReturnsWeight(long w, long expected)
        {
            var g = BuildGraph(2, (1, 2, w));
            long[] dist = new long[2];
            int[] prev = new int[2];

            DijkstraCore.Run(g, 0, dist, prev);

            Assert.Equal(expected, dist[1]);
        }
    }
}