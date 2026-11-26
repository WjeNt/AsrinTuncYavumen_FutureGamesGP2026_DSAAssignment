using System;
using System.Diagnostics;

namespace Utils
{
    public static class Benchmark
    {
        public static double Measure(Action action, int iterations = 1)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            for (int i = 0; i < iterations; i++)
            {
                action();
            }

            stopwatch.Stop();
            return stopwatch.Elapsed.TotalMilliseconds / iterations;
        } 
    }
}
