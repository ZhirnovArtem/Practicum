using System;
using System.IO;
using Dijkstra;
using Xunit;

namespace PartA.Tests
{
    public class CliTests
    {
        private static string ExamplesDir =>
            Path.Combine(AppContext.BaseDirectory, "examples");

        [Theory]
        [InlineData("01.in")]
        public void Run_Example_MatchesOutFile(string fileName)
        {
            string inPath = Path.Combine(ExamplesDir, fileName);
            string outPath = Path.ChangeExtension(inPath, ".out");

            string expected = File.ReadAllText(outPath).Replace("\r\n", "\n");
            var sw = new StringWriter { NewLine = "\n" };

            int code = Program.Run(new[] { inPath }, sw);

            Assert.Equal(expected, sw.ToString());
            Assert.Equal(expected.StartsWith("ERROR:") ? 1 : 0, code);
        }
    }
}