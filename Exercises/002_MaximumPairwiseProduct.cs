using System;
using System.Text;
using DsaPractice.Runtime;

namespace DsaPractice.Exercises
{
    /// <summary>
    /// Exercise 002 — Maximum Pairwise Product.
    ///
    /// Problem:
    /// Given a sequence of non-negative integers, compute:
    ///     max(a[i] * a[j]) for all 0 &lt;= i &lt; j &lt; n.
    ///
    /// Manual input format:
    /// - n
    /// - a1 a2 ... an
    ///
    /// Output:
    /// - the maximum product of two distinct elements.
    ///
    /// Execution modes:
    /// - Solve:
    ///   parse -> validate -> solve once -> print answer
    /// - Stress:
    ///   repeatedly generate cases and compare baseline vs optimized
    ///
    /// Design notes:
    /// - The public solution entry point for normal execution is <see cref="Solve(long[])"/>.
    /// - Stress mode intentionally bypasses <see cref="RunContext.Mode"/> and compares
    ///   both implementations explicitly.
    /// </summary>
    public sealed class _002_MaximumPairwiseProduct : IExercise, ISimulatableExercise
    {
        #region Constants

        /// <summary>
        /// Maximum number of values to print in detailed stress mode before truncating the array.
        /// This prevents extremely large console spam for high-scale inputs.
        /// </summary>
        private const int DetailedArrayPreviewLimit = 40;

        #endregion

        #region Metadata

        /// <summary>
        /// Exercise identifier derived from type name convention:
        /// _###_Name (e.g., _002_MaximumPairwiseProduct → "002").
        /// Cached as static readonly to keep it immutable at runtime.
        /// </summary>
        private static readonly string _id = Utils.GetExerciseIdFromType(typeof(_002_MaximumPairwiseProduct));

        /// <summary>
        /// Exercise identifier (e.g., "002").
        /// </summary>
        public string Id => _id;

        /// <summary>
        /// Short title for the exercise.
        /// </summary>
        public string Title => "Maximum Pairwise Product - max(a[i] * a[j])";

        /// <summary>
        /// Problem statement displayed by the launcher (practice mode).
        /// </summary>
        public string Description =>
        """
        Given a sequence of non-negative integers, compute the maximum pairwise product.
        The maximum pairwise product is defined as max(a[i] * a[j]) for all 0 <= i < j < n.

        Input:
        n
        a1 a2 ... an   (space/newline separated)

        Output:
        The maximum product of two distinct numbers in the sequence.
        """;

        #endregion

        #region Public API

        /// <summary>
        /// Executes the exercise according to <see cref="RunContext.Execution"/>.
        /// </summary>
        public void Run()
        {
            switch (RunContext.Execution)
            {
                case ExecutionMode.Solve:
                    RunSolveMode();
                    break;

                case ExecutionMode.Stress:
                    RunStressMode();
                    break;

                default:
                    throw new InvalidOperationException($"Unsupported execution mode: {RunContext.Execution}");
            }
        }

        /// <inheritdoc />
        public string[] BuildSimulatedTokens(DataScale scale)
        {
            return scale switch
            {
                DataScale.Manual => Utils.ReadTokens(),
                DataScale.Small => BuildSimulatedTokensSmall(),
                DataScale.Medium => BuildSimulatedTokensMedium(),
                DataScale.High => BuildSimulatedTokensHigh(),
                DataScale.Custom => BuildSimulatedTokensCustom(),
                _ => Utils.ReadTokens()
            };
        }

        #endregion

        #region Solve mode

        /// <summary>
        /// Standard exercise flow:
        /// parse -> validate -> solve -> print.
        /// </summary>
        private void RunSolveMode()
        {
            string[] tokens = ReadTokensByScale();

            if (!TryParseInput(tokens, out long[] values, out string error))
            {
                Console.WriteLine(error);
                return;
            }

            long result;

            if (RunContext.TelemetryEnabled)
            {
                var (value, telemetry) = AlgoTelemetry.Measure(() => Solve(values));
                result = value;

                AlgoTelemetry.Print(
                    $"{Id} {RunContext.Mode} scale={RunContext.Scale} n={values.Length}",
                    telemetry);
            }
            else
            {
                result = Solve(values);
            }

            Print(result);
        }

        #endregion

        #region Stress mode

        /// <summary>
        /// Executes repeated randomized comparison between baseline and optimized implementations.
        ///
        /// Stop conditions:
        /// - First mismatch found
        /// - Stress iteration limit reached
        /// - Manual termination by the user (if iteration limit is null)
        /// </summary>
        private void RunStressMode()
        {
            if (RunContext.Scale == DataScale.Manual)
            {
                Console.WriteLine("Stress mode requires simulated input. Use small, medium, high or custom scale.");
                return;
            }

            var rng = RunContext.Seed.HasValue
                ? new Random(RunContext.Seed.Value)
                : new Random();

            int iteration = 0;

            while (!RunContext.StressIterations.HasValue || iteration < RunContext.StressIterations.Value)
            {
                long[] testCase = GenerateStressCase(rng, RunContext.Scale);

                long baseline;
                long optimized;

                AlgoTelemetry.TelemetryResult? baselineTelemetry = null;
                AlgoTelemetry.TelemetryResult? optimizedTelemetry = null;

                if (RunContext.TelemetryEnabled)
                {
                    var (baselineValue, baselineMeasured) = AlgoTelemetry.Measure(() => SolveBaseline(testCase));
                    var (optimizedValue, optimizedMeasured) = AlgoTelemetry.Measure(() => SolveOptimized(testCase));

                    baseline = baselineValue;
                    optimized = optimizedValue;
                    baselineTelemetry = baselineMeasured;
                    optimizedTelemetry = optimizedMeasured;
                }
                else
                {
                    baseline = SolveBaseline(testCase);
                    optimized = SolveOptimized(testCase);
                }

                bool shouldPrint = ShouldPrintStressProgress(iteration);
                bool isMismatch = baseline != optimized;

                if (isMismatch)
                {
                    PrintStressFailure(iteration, testCase, baseline, optimized, baselineTelemetry, optimizedTelemetry);
                    return;
                }

                if (shouldPrint)
                {
                    PrintStressProgress(iteration, testCase, baseline, optimized, baselineTelemetry, optimizedTelemetry);
                }

                iteration++;
            }

            Console.WriteLine("[Stress] Completed successfully. No mismatches found.");
        }

        /// <summary>
        /// Returns true when the current iteration should emit a progress line.
        /// </summary>
        private static bool ShouldPrintStressProgress(int iteration)
        {
            if (RunContext.StressOutput == StressOutputMode.FailureOnly)
                return false;

            int every = RunContext.StressPrintEvery < 1 ? 1 : RunContext.StressPrintEvery;
            return iteration % every == 0;
        }

        /// <summary>
        /// Prints stress progress according to the configured output mode.
        /// </summary>
        private static void PrintStressProgress(
            int iteration,
            long[] testCase,
            long baseline,
            long optimized,
            AlgoTelemetry.TelemetryResult? baselineTelemetry,
            AlgoTelemetry.TelemetryResult? optimizedTelemetry)
        {
            switch (RunContext.StressOutput)
            {
                case StressOutputMode.Summary:
                    PrintStressSummary(iteration, testCase);
                    break;

                case StressOutputMode.Detailed:
                    PrintStressDetailed(iteration, testCase, baseline, optimized, baselineTelemetry, optimizedTelemetry);
                    break;

                case StressOutputMode.FailureOnly:
                default:
                    break;
            }
        }

        /// <summary>
        /// Prints a compact stress progress line.
        /// </summary>
        private static void PrintStressSummary(int iteration, long[] testCase)
        {
            Console.WriteLine($"[Stress] OK iteration={iteration} n={testCase.Length}");
        }

        /// <summary>
        /// Prints a detailed trace entry for one stress iteration.
        /// This mode is intended for learning and debugging.
        /// </summary>
        private static void PrintStressDetailed(
            int iteration,
            long[] testCase,
            long baseline,
            long optimized,
            AlgoTelemetry.TelemetryResult? baselineTelemetry,
            AlgoTelemetry.TelemetryResult? optimizedTelemetry)
        {
            Console.WriteLine($"[Stress][Case] iteration={iteration}");
            Console.WriteLine($"n={testCase.Length}");
            Console.WriteLine($"array={FormatArrayPreview(testCase, DetailedArrayPreviewLimit)}");
            Console.WriteLine($"baseline={baseline}");
            Console.WriteLine($"optimized={optimized}");
            Console.WriteLine("status=OK");

            if (RunContext.TelemetryEnabled &&
                baselineTelemetry.HasValue &&
                optimizedTelemetry.HasValue)
            {
                Console.WriteLine($"baselineTelemetry={FormatTelemetry(baselineTelemetry.Value)}");
                Console.WriteLine($"optimizedTelemetry={FormatTelemetry(optimizedTelemetry.Value)}");
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Prints a full mismatch report and stops the stress run.
        /// Always prints in detail, regardless of the configured output mode.
        /// </summary>
        private static void PrintStressFailure(
            int iteration,
            long[] testCase,
            long baseline,
            long optimized,
            AlgoTelemetry.TelemetryResult? baselineTelemetry,
            AlgoTelemetry.TelemetryResult? optimizedTelemetry)
        {
            Console.WriteLine("[Stress] Wrong answer found.");
            Console.WriteLine($"[Stress] Iteration: {iteration}");
            Console.WriteLine($"[Stress] n: {testCase.Length}");
            Console.WriteLine($"[Stress] Array: {FormatArrayPreview(testCase, DetailedArrayPreviewLimit)}");
            Console.WriteLine($"[Stress] Baseline:  {baseline}");
            Console.WriteLine($"[Stress] Optimized: {optimized}");

            if (RunContext.TelemetryEnabled &&
                baselineTelemetry.HasValue &&
                optimizedTelemetry.HasValue)
            {
                Console.WriteLine($"[Stress] Baseline telemetry:  {FormatTelemetry(baselineTelemetry.Value)}");
                Console.WriteLine($"[Stress] Optimized telemetry: {FormatTelemetry(optimizedTelemetry.Value)}");
            }
        }

        /// <summary>
        /// Formats telemetry into a single compact string suitable for inline detailed trace output.
        /// </summary>
        private static string FormatTelemetry(AlgoTelemetry.TelemetryResult telemetry)
        {
            return
                $"Time: {telemetry.ElapsedMilliseconds} ms | " +
                $"Alloc: {telemetry.AllocatedBytes:N0} B | " +
                $"GC: Gen0={telemetry.Gen0Collections}, Gen1={telemetry.Gen1Collections}, Gen2={telemetry.Gen2Collections}";
        }

        /// <summary>
        /// Formats an array for console printing with truncation when it grows too large.
        /// </summary>
        private static string FormatArrayPreview(long[] values, int previewLimit)
        {
            if (values.Length <= previewLimit)
                return string.Join(" ", values);

            int headCount = previewLimit;
            var sb = new StringBuilder();

            for (int i = 0; i < headCount; i++)
            {
                if (i > 0)
                    sb.Append(' ');

                sb.Append(values[i]);
            }

            sb.Append($" ... (total={values.Length})");
            return sb.ToString();
        }

        #endregion

        #region Token source

        /// <summary>
        /// Reads tokens either from stdin or from an exercise-defined generator,
        /// depending on <see cref="RunContext.Scale"/>.
        /// </summary>
        private string[] ReadTokensByScale()
        {
            return RunContext.Scale == DataScale.Manual
                ? Utils.ReadTokens()
                : BuildSimulatedTokens(RunContext.Scale);
        }

        /// <summary>
        /// Small deterministic simulated dataset.
        /// Project convention for this exercise:
        /// n in [2..300].
        /// </summary>
        private static string[] BuildSimulatedTokensSmall()
        {
            var rng = CreateDeterministicExerciseRandom();
            int n = rng.Next(2, 301);
            return BuildTokensWithRandomArray(rng, n, maxValue: 1_000);
        }

        /// <summary>
        /// Medium deterministic simulated dataset.
        /// Project convention for this exercise:
        /// n in [1000..6500].
        /// </summary>
        private static string[] BuildSimulatedTokensMedium()
        {
            var rng = CreateDeterministicExerciseRandom();
            int n = rng.Next(1000, 6501);
            return BuildTokensWithRandomArray(rng, n, maxValue: 10_000);
        }

        /// <summary>
        /// High deterministic simulated dataset intended to stress the optimized solution.
        /// </summary>
        private static string[] BuildSimulatedTokensHigh()
        {
            var rng = CreateDeterministicExerciseRandom();
            int n = 50_000;
            return BuildTokensWithRandomArray(rng, n, maxValue: 100_000);
        }

        /// <summary>
        /// Deterministic custom dataset for a known edge/regression case.
        /// </summary>
        private static string[] BuildSimulatedTokensCustom()
        {
            long[] values = { 7, 7, 7, 7 };
            return BuildTokens(values);
        }

        /// <summary>
        /// Builds tokens from a random array.
        /// </summary>
        private static string[] BuildTokensWithRandomArray(Random rng, int n, int maxValue)
        {
            var values = new long[n];

            for (int i = 0; i < n; i++)
                values[i] = rng.Next(0, maxValue + 1);

            return BuildTokens(values);
        }

        /// <summary>
        /// Converts a numeric array into standard stdin-like tokens.
        /// </summary>
        private static string[] BuildTokens(long[] values)
        {
            var tokens = new string[values.Length + 1];
            tokens[0] = values.Length.ToString();

            for (int i = 0; i < values.Length; i++)
                tokens[i + 1] = values[i].ToString();

            return tokens;
        }

        /// <summary>
        /// Exercise-level deterministic RNG for non-stress simulated runs.
        /// </summary>
        private static Random CreateDeterministicExerciseRandom()
        {
            return new Random(RunContext.Seed ?? 12345);
        }

        #endregion

        #region Stress case generation

        /// <summary>
        /// Generates one stress test case directly as a value array.
        ///
        /// Philosophy:
        /// - Small: keep the baseline very fast and iterate many times.
        /// - Medium: larger cases, still usually reasonable.
        /// - High: bigger stress for optimized path, but still bounded enough to avoid
        ///   completely impractical baseline runs.
        /// - Custom: fixed deterministic regression case.
        /// </summary>
        private static long[] GenerateStressCase(Random rng, DataScale scale)
        {
            return scale switch
            {
                DataScale.Small => GenerateRandomArray(rng, nMin: 2, nMaxInclusive: 10, maxValue: 100_000),
                DataScale.Medium => GenerateRandomArray(rng, nMin: 2, nMaxInclusive: 200, maxValue: 100_000),
                DataScale.High => GenerateRandomArray(rng, nMin: 2, nMaxInclusive: 2_000, maxValue: 100_000),
                DataScale.Custom => new long[] { 0, 1, 100_000, 100_000 },
                _ => throw new InvalidOperationException($"Unsupported stress scale: {scale}")
            };
        }

        /// <summary>
        /// Generates a random non-negative array.
        /// </summary>
        private static long[] GenerateRandomArray(Random rng, int nMin, int nMaxInclusive, int maxValue)
        {
            int n = rng.Next(nMin, nMaxInclusive + 1);
            var data = new long[n];

            for (int i = 0; i < n; i++)
                data[i] = rng.Next(0, maxValue + 1);

            return data;
        }

        #endregion

        #region Parsing / validation

        /// <summary>
        /// Parses the standard input format for this exercise.
        /// </summary>
        private static bool TryParseInput(string[] tokens, out long[] values, out string error)
        {
            values = Array.Empty<long>();
            error = string.Empty;

            if (tokens == null || tokens.Length == 0)
            {
                error = "Invalid input. Expected: n followed by n integers.";
                return false;
            }

            if (!int.TryParse(tokens[0], out int n))
            {
                error = "Invalid input. 'n' must be an integer.";
                return false;
            }

            if (n < 2)
            {
                error = "Invalid input. 'n' must be >= 2.";
                return false;
            }

            if (tokens.Length < n + 1)
            {
                error = $"Invalid input. Expected {n} integers after n.";
                return false;
            }

            var arr = new long[n];

            for (int i = 0; i < n; i++)
            {
                if (!long.TryParse(tokens[i + 1], out long x))
                {
                    error = $"Invalid input. Element #{i + 1} is not an integer.";
                    return false;
                }

                if (x < 0)
                {
                    error = $"Invalid input. Element #{i + 1} must be non-negative.";
                    return false;
                }

                arr[i] = x;
            }

            values = arr;
            return true;
        }

        #endregion

        #region Core logic

        /// <summary>
        /// Single public solution entry point for normal solve execution.
        /// Routes to the strategy selected in <see cref="RunContext.Mode"/>.
        /// </summary>
        private static long Solve(long[] numbers)
        {
            return RunContext.Mode switch
            {
                SolutionMode.Baseline => SolveBaseline(numbers),
                SolutionMode.Optimized => SolveOptimized(numbers),
                _ => throw new InvalidOperationException($"Unsupported solution mode: {RunContext.Mode}")
            };
        }

        /// <summary>
        /// Baseline O(n^2) implementation.
        /// Checks all pairs and tracks the maximum product.
        /// </summary>
        private static long SolveBaseline(long[] numbers)
        {
            long result = 0;
            int n = numbers.Length;

            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    long product = numbers[i] * numbers[j];
                    if (product > result)
                        result = product;
                }
            }

            return result;
        }

        /// <summary>
        /// Optimized O(n) implementation.
        /// Tracks the two largest values seen so far.
        ///
        /// Correctness notes:
        /// - The largest and second largest are always from distinct positions.
        /// - Duplicate maxima are handled correctly.
        /// </summary>
        private static long SolveOptimized(long[] numbers)
        {
            int maxIndex1 = -1;
            int maxIndex2 = -1;

            for (int i = 0; i < numbers.Length; i++)
            {
                if (maxIndex1 == -1 || numbers[i] > numbers[maxIndex1])
                {
                    maxIndex2 = maxIndex1;
                    maxIndex1 = i;
                    continue;
                }

                if (maxIndex2 == -1 || numbers[i] > numbers[maxIndex2])
                {
                    maxIndex2 = i;
                }
            }

            return numbers[maxIndex1] * numbers[maxIndex2];
        }

        /// <summary>
        /// Prints the final answer for normal solve mode.
        /// </summary>
        private static void Print(long value)
        {
            Console.WriteLine(value);
        }

        #endregion
    }
}