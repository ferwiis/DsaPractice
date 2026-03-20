using System;
using System.Diagnostics;

namespace DsaPractice.Runtime
{
    /// <summary>
    /// Lightweight telemetry helpers for DSA practice.
    ///
    /// What it measures:
    /// - elapsed time
    /// - managed allocations
    /// - GC collection deltas
    ///
    /// What it does NOT prove:
    /// - exact theoretical complexity
    ///
    /// Use it as a learning/debug signal, not as a substitute for algorithmic reasoning.
    /// </summary>
    public static class AlgoTelemetry
    {
        #region Nested types

        /// <summary>
        /// Captures basic metrics for one measured execution.
        /// </summary>
        public readonly struct TelemetryResult
        {
            public TelemetryResult(
                long elapsedMilliseconds,
                long allocatedBytes,
                int gen0Collections,
                int gen1Collections,
                int gen2Collections)
            {
                ElapsedMilliseconds = elapsedMilliseconds;
                AllocatedBytes = allocatedBytes;
                Gen0Collections = gen0Collections;
                Gen1Collections = gen1Collections;
                Gen2Collections = gen2Collections;
            }

            /// <summary>
            /// Elapsed execution time in milliseconds.
            /// </summary>
            public long ElapsedMilliseconds { get; }

            /// <summary>
            /// Managed bytes allocated during the measured region.
            /// </summary>
            public long AllocatedBytes { get; }

            /// <summary>
            /// Delta of generation 0 GC collections.
            /// </summary>
            public int Gen0Collections { get; }

            /// <summary>
            /// Delta of generation 1 GC collections.
            /// </summary>
            public int Gen1Collections { get; }

            /// <summary>
            /// Delta of generation 2 GC collections.
            /// </summary>
            public int Gen2Collections { get; }
        }

        #endregion

        #region Public API

        /// <summary>
        /// Measures an action with timing, allocations and GC deltas.
        /// </summary>
        public static TelemetryResult Measure(Action action, bool forceFullGcBefore = true)
        {
            if (action == null)
                throw new ArgumentNullException(nameof(action));

            if (forceFullGcBefore)
                ForceFullGc();

            long beforeAlloc = GC.GetTotalAllocatedBytes(precise: true);
            int g0Before = GC.CollectionCount(0);
            int g1Before = GC.CollectionCount(1);
            int g2Before = GC.CollectionCount(2);

            var sw = Stopwatch.StartNew();
            action();
            sw.Stop();

            long afterAlloc = GC.GetTotalAllocatedBytes(precise: true);
            int g0After = GC.CollectionCount(0);
            int g1After = GC.CollectionCount(1);
            int g2After = GC.CollectionCount(2);

            return new TelemetryResult(
                elapsedMilliseconds: sw.ElapsedMilliseconds,
                allocatedBytes: afterAlloc - beforeAlloc,
                gen0Collections: g0After - g0Before,
                gen1Collections: g1After - g1Before,
                gen2Collections: g2After - g2Before);
        }

        /// <summary>
        /// Measures a function and returns both its value and telemetry.
        /// </summary>
        public static (T value, TelemetryResult telemetry) Measure<T>(Func<T> func, bool forceFullGcBefore = true)
        {
            if (func == null)
                throw new ArgumentNullException(nameof(func));

            T value = default!;
            TelemetryResult telemetry = Measure((Action)(() => { value = func(); }), forceFullGcBefore);
            return (value, telemetry);
        }

        /// <summary>
        /// Prints telemetry in one compact line.
        /// </summary>
        public static void Print(string label, TelemetryResult result)
        {
            Console.WriteLine(
                $"[Telemetry] {label} | Time: {result.ElapsedMilliseconds} ms | " +
                $"Alloc: {result.AllocatedBytes:N0} B | " +
                $"GC: Gen0={result.Gen0Collections}, Gen1={result.Gen1Collections}, Gen2={result.Gen2Collections}");
        }

        /// <summary>
        /// Prints a simple empirical growth comparison for runs at n and 2n.
        /// </summary>
        public static void PrintEmpiricalGrowth(long n, long tN_ms, long t2N_ms)
        {
            if (tN_ms <= 0 || t2N_ms <= 0)
            {
                Console.WriteLine("[Telemetry] Empirical growth: insufficient timing resolution (0 ms).");
                return;
            }

            double ratio = (double)t2N_ms / tN_ms;
            Console.WriteLine(
                $"[Telemetry] Empirical growth | n={n} => {tN_ms} ms | 2n={2 * n} => {t2N_ms} ms | ratio={ratio:F2}x");
        }

        #endregion

        #region Helpers

        /// <summary>
        /// Performs a full GC cycle to reduce measurement noise.
        /// </summary>
        private static void ForceFullGc()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }

        #endregion
    }
}