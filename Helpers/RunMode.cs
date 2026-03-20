namespace DsaPractice.Runtime
{
    /// <summary>
    /// Defines which algorithm implementation should be used when the exercise
    /// is executed in normal solve mode.
    ///
    /// Typical semantics:
    /// - Baseline: straightforward or brute-force reference implementation.
    /// - Optimized: asymptotically better implementation intended for production
    ///   or final submission.
    ///
    /// Important:
    /// - In stress mode, exercises usually compare both implementations directly,
    ///   so this enum becomes informational rather than decisive.
    /// </summary>
    public enum SolutionMode
    {
        /// <summary>
        /// Straightforward/reference solution, usually easier to reason about
        /// but slower.
        /// </summary>
        Baseline = 0,

        /// <summary>
        /// Best practical solution for the exercise under the expected constraints.
        /// </summary>
        Optimized = 1
    }

    /// <summary>
    /// Legacy input-source selector kept for backward compatibility.
    ///
    /// Recommendation:
    /// - Prefer <see cref="DataScale"/> as the main mechanism going forward.
    /// - This enum may remain while older exercises migrate progressively.
    /// </summary>
    public enum InputMode
    {
        /// <summary>
        /// Read tokens from standard input.
        /// </summary>
        ManualTokens = 0,

        /// <summary>
        /// Generate tokens inside the exercise.
        /// </summary>
        Simulated = 1
    }

    /// <summary>
    /// Defines the purpose of the current run.
    ///
    /// Important distinction:
    /// - Solve: execute one solution once and print its answer.
    /// - Stress: repeatedly generate test cases and compare reference vs optimized.
    ///
    /// This is intentionally separate from <see cref="DataScale"/> because:
    /// - Simulating input is not the same as stress testing.
    /// - A single simulated case can still be a normal solve run.
    /// </summary>
    public enum ExecutionMode
    {
        /// <summary>
        /// Normal execution:
        /// parse input, solve once, print result.
        /// </summary>
        Solve = 0,

        /// <summary>
        /// Stress execution:
        /// repeatedly generate cases and compare implementations until failure
        /// or until the configured iteration limit is reached.
        /// </summary>
        Stress = 1
    }

    /// <summary>
    /// Defines how much information should be printed during stress testing.
    ///
    /// This setting complements <see cref="RunContext.StressPrintEvery"/>:
    /// - StressPrintEvery controls frequency.
    /// - StressOutputMode controls detail depth.
    /// </summary>
    public enum StressOutputMode
    {
        /// <summary>
        /// Print only when a mismatch is found or when the stress run completes.
        /// Best option for long unattended executions.
        /// </summary>
        FailureOnly = 0,

        /// <summary>
        /// Print a compact progress line every N iterations.
        /// Example:
        /// [Stress] OK iteration=500 n=123
        /// </summary>
        Summary = 1,

        /// <summary>
        /// Print the full generated case, results and optional telemetry
        /// every N iterations.
        /// Best option for learning, debugging and tracing.
        /// </summary>
        Detailed = 2
    }
}