using System;

namespace DsaPractice.Runtime
{
    /// <summary>
    /// Global runtime context configured by <c>Program.cs</c>.
    ///
    /// Purpose:
    /// - Centralize execution knobs without bloating <c>IExercise</c> signatures.
    /// - Make all exercises read from a single process-wide configuration source.
    ///
    /// Main axes:
    /// - <see cref="Execution"/>: solve vs stress
    /// - <see cref="Mode"/>: baseline vs optimized
    /// - <see cref="Scale"/>: manual vs simulated size/profile
    /// - <see cref="StressOutput"/>: failure-only vs summary vs detailed
    /// - <see cref="TelemetryEnabled"/>: diagnostics on/off
    ///
    /// Notes:
    /// - Static mutable state is acceptable for this console runner.
    /// - For strict autograders, keep telemetry and headers disabled.
    /// </summary>
    public static class RunContext
    {
        #region Execution purpose

        /// <summary>
        /// Defines whether the current run is a normal solve execution
        /// or a stress-testing session.
        /// </summary>
        public static ExecutionMode Execution { get; set; } = ExecutionMode.Solve;

        #endregion

        #region Solution strategy

        /// <summary>
        /// Selected strategy for normal solve execution.
        ///
        /// In stress mode, exercises typically compare both implementations directly,
        /// so this value becomes informational rather than decisive.
        /// </summary>
        public static SolutionMode Mode { get; set; } = SolutionMode.Optimized;

        #endregion

        #region Input selection

        /// <summary>
        /// Standardized input selector used across exercises.
        ///
        /// Preferred source of truth for input origin/size.
        /// </summary>
        public static DataScale Scale { get; set; } = DataScale.Manual;

        /// <summary>
        /// Legacy compatibility input mode.
        ///
        /// Recommendation:
        /// - Prefer <see cref="Scale"/> for all new code.
        /// </summary>
        public static InputMode Input { get; set; } = InputMode.ManualTokens;

        /// <summary>
        /// Legacy compatibility simulation scenario string.
        ///
        /// Recommendation:
        /// - Keep exercise-specific deterministic scenarios inside the exercise
        ///   and prefer <see cref="Scale"/> plus <see cref="DataScale.Custom"/>.
        /// </summary>
        public static string SimulationScenario { get; set; } = "small";

        #endregion

        #region Stress testing controls

        /// <summary>
        /// Optional random seed used for reproducible simulated and stress runs.
        ///
        /// Null means "use non-deterministic/default random behavior".
        /// </summary>
        public static int? Seed { get; set; } = 12345;

        /// <summary>
        /// Maximum number of stress iterations.
        ///
        /// If null, the stress loop may run indefinitely until a mismatch is found
        /// or the user stops execution manually.
        /// </summary>
        public static int? StressIterations { get; set; } = 10_000;

        /// <summary>
        /// Controls how often stress progress is printed.
        ///
        /// Example:
        /// - 1 prints every iteration.
        /// - 100 prints every 100 iterations.
        ///
        /// This property controls frequency, not detail depth.
        /// Detail depth is controlled by <see cref="StressOutput"/>.
        /// </summary>
        public static int StressPrintEvery { get; set; } = 100;

        /// <summary>
        /// Controls how much information is printed during stress runs.
        ///
        /// Typical usage:
        /// - FailureOnly: long unattended runs.
        /// - Summary: compact iterative progress.
        /// - Detailed: educational/debugging trace.
        /// </summary>
        public static StressOutputMode StressOutput { get; set; } = StressOutputMode.Summary;

        #endregion

        #region Output / diagnostics

        /// <summary>
        /// Enables or disables telemetry output.
        ///
        /// Telemetry is intended for local practice and diagnostics, not for strict judges.
        /// </summary>
        public static bool TelemetryEnabled { get; set; } = true;

        /// <summary>
        /// Enables or disables launcher header output.
        ///
        /// For autograders, this should usually be false.
        /// </summary>
        public static bool HeaderEnabled { get; set; } = true;

        #endregion
    }
}