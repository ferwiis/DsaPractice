using System;
using DsaPractice.Runtime;

namespace DsaPractice
{
    /// <summary>
    /// Console launcher for DSA exercises.
    ///
    /// Responsibilities:
    /// - Discover exercises dynamically through reflection.
    /// - Resolve which exercise to run.
    /// - Apply global runtime settings to <see cref="RunContext"/>.
    /// - Provide a friendly interactive experience for local practice.
    ///
    /// Supported execution axes:
    /// - Execution: solve / stress
    /// - Solution mode: baseline / optimized
    /// - Scale: manual / small / medium / high / custom
    /// - Stress output: failure-only / summary / detailed
    ///
    /// CLI examples:
    /// - dotnet run -- 002
    /// - dotnet run -- 002 solve optimized manual
    /// - dotnet run -- 002 solve baseline small
    /// - dotnet run -- 002 stress small --iterations=10000 --seed=12345
    /// - dotnet run -- 002 stress medium --stress-output=detailed --print-every=1
    /// - dotnet run -- 002 stress high --stress-output=failure-only --no-telemetry --no-header
    ///
    /// Notes for autograders:
    /// - Disable headers and telemetry to avoid contaminating output.
    /// </summary>
    public static class Program
    {
        #region Main

        /// <summary>
        /// Entry point.
        /// </summary>
        public static void Main(string[] args)
        {
            ApplyGlobalRunContext(args);

            var registry = new ExerciseRegistry
            {
                MenuMode = ExerciseRegistry.MenuMetadataMode.InstantiateForMenu
            };

            if (!registry.HasExercises)
            {
                Console.WriteLine("No exercises discovered yet.");
                return;
            }

            var selection = ExerciseSelection.Resolve(registry, args);

            if (!selection.Found)
            {
                Console.WriteLine(selection.ErrorMessage);

                if (args.Length > 0)
                    registry.PrintMenu();

                return;
            }

            if (args.Length == 0)
            {
                ConfigureInteractiveRunContext();
            }

            if (RunContext.HeaderEnabled)
            {
                PrintHeader(
                    selection.ExerciseIdDisplay,
                    selection.ExerciseTitle,
                    selection.ExerciseDescription);
            }

            var exercise = registry.CreateByNumericId(selection.ExerciseNumericId);
            exercise.Run();
        }

        #endregion

        #region Global context configuration

        /// <summary>
        /// Applies global CLI settings into <see cref="RunContext"/>.
        ///
        /// Rules:
        /// - Solve mode:
        ///   - may use Manual/Small/Medium/High/Custom
        ///   - uses <see cref="SolutionMode"/>
        ///
        /// - Stress mode:
        ///   - ignores <see cref="SolutionMode"/> conceptually
        ///   - should use simulated scales only (Small/Medium/High/Custom)
        ///   - allows seed / iterations / output mode / print frequency configuration
        /// </summary>
        private static void ApplyGlobalRunContext(string[] args)
        {
            RunContext.Execution = ParseExecutionOrDefault(args);
            RunContext.Mode = ParseModeOrDefault(args);
            RunContext.Scale = ParseScaleOrDefault(args);
            RunContext.StressOutput = ParseStressOutputOrDefault(args);

            RunContext.TelemetryEnabled = !HasToken(args, "--no-telemetry");
            RunContext.HeaderEnabled = !HasToken(args, "--no-header");

            RunContext.Seed = ParseNullableIntOption(args, "--seed=", defaultValue: 12345);
            RunContext.StressIterations = ParseNullableIntOption(args, "--iterations=", defaultValue: 10_000);

            int stressPrintEvery = ParseIntOption(args, "--print-every=", defaultValue: 100);
            RunContext.StressPrintEvery = stressPrintEvery < 1 ? 1 : stressPrintEvery;

            NormalizeRunContextAfterParsing();
        }

        /// <summary>
        /// Interactive configuration flow used when no CLI arguments are provided.
        ///
        /// UX rules:
        /// - Ask execution first.
        /// - If solve:
        ///   ask mode, scale, telemetry.
        /// - If stress:
        ///   ask seed, scale, iterations, output mode, print-every, telemetry.
        ///   Do NOT ask solution mode.
        /// </summary>
        private static void ConfigureInteractiveRunContext()
        {
            RunContext.Execution = AskExecutionOrKeepDefault(RunContext.Execution);

            if (RunContext.Execution == ExecutionMode.Solve)
            {
                RunContext.Mode = AskModeOrKeepDefault(RunContext.Mode);
                RunContext.Scale = AskSolveScaleOrKeepDefault(RunContext.Scale);
                RunContext.TelemetryEnabled = AskTelemetryOrKeepDefault(RunContext.TelemetryEnabled);
            }
            else
            {
                RunContext.Seed = AskSeedOrKeepDefault(RunContext.Seed);
                RunContext.Scale = AskStressScaleOrKeepDefault(RunContext.Scale);
                RunContext.StressIterations = AskStressIterationsOrKeepDefault(RunContext.StressIterations);
                RunContext.StressOutput = AskStressOutputOrKeepDefault(RunContext.StressOutput);
                RunContext.StressPrintEvery = AskStressPrintEveryOrKeepDefault(RunContext.StressPrintEvery);
                RunContext.TelemetryEnabled = AskTelemetryOrKeepDefault(RunContext.TelemetryEnabled);
            }

            NormalizeRunContextAfterParsing();
        }

        /// <summary>
        /// Enforces cross-setting consistency after CLI or interactive parsing.
        ///
        /// Current normalization rules:
        /// - Stress mode cannot use Manual scale, so it falls back to Small.
        /// - Stress print frequency must be >= 1.
        /// </summary>
        private static void NormalizeRunContextAfterParsing()
        {
            if (RunContext.Execution == ExecutionMode.Stress &&
                RunContext.Scale == DataScale.Manual)
            {
                RunContext.Scale = DataScale.Small;
            }

            if (RunContext.StressPrintEvery < 1)
            {
                RunContext.StressPrintEvery = 1;
            }
        }

        #endregion

        #region CLI parsing

        /// <summary>
        /// Case-insensitive token existence check.
        /// </summary>
        private static bool HasToken(string[] args, string token)
        {
            foreach (var arg in args)
            {
                if (string.Equals(arg, token, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Parses solve/stress.
        /// Defaults to solve.
        /// </summary>
        private static ExecutionMode ParseExecutionOrDefault(string[] args)
        {
            foreach (var arg in args)
            {
                string raw = (arg ?? string.Empty).Trim().ToLowerInvariant();

                if (raw is "solve" or "run" or "normal")
                    return ExecutionMode.Solve;

                if (raw is "stress" or "stresstest" or "stress-test")
                    return ExecutionMode.Stress;
            }

            return ExecutionMode.Solve;
        }

        /// <summary>
        /// Parses baseline/optimized.
        /// Defaults to optimized.
        ///
        /// Note:
        /// - In stress mode this value is effectively informational/ignored by the exercise,
        ///   since stress compares both implementations explicitly.
        /// </summary>
        private static SolutionMode ParseModeOrDefault(string[] args)
        {
            foreach (var arg in args)
            {
                string raw = (arg ?? string.Empty).Trim().ToLowerInvariant();

                if (raw is "b" or "base" or "baseline" or "classic")
                    return SolutionMode.Baseline;

                if (raw is "o" or "opt" or "optimal" or "optimized")
                    return SolutionMode.Optimized;
            }

            return SolutionMode.Optimized;
        }

        /// <summary>
        /// Parses manual/small/medium/high/custom.
        /// Defaults to manual.
        /// </summary>
        private static DataScale ParseScaleOrDefault(string[] args)
        {
            foreach (var arg in args)
            {
                string raw = (arg ?? string.Empty).Trim().ToLowerInvariant();

                if (raw is "manual" or "stdin") return DataScale.Manual;
                if (raw is "small") return DataScale.Small;
                if (raw is "medium") return DataScale.Medium;
                if (raw is "high") return DataScale.High;
                if (raw is "custom") return DataScale.Custom;
            }

            return DataScale.Manual;
        }

        /// <summary>
        /// Parses the stress output mode.
        ///
        /// Supported forms:
        /// - failure-only
        /// - failureonly
        /// - failure
        /// - summary
        /// - detailed
        ///
        /// Also supports:
        /// - --stress-output=detailed
        /// </summary>
        private static StressOutputMode ParseStressOutputOrDefault(string[] args)
        {
            foreach (var arg in args)
            {
                string raw = (arg ?? string.Empty).Trim().ToLowerInvariant();

                if (raw.StartsWith("--stress-output=", StringComparison.OrdinalIgnoreCase))
                {
                    raw = raw.Substring("--stress-output=".Length).Trim().ToLowerInvariant();
                }

                if (raw is "failure-only" or "failureonly" or "failure")
                    return StressOutputMode.FailureOnly;

                if (raw is "summary")
                    return StressOutputMode.Summary;

                if (raw is "detailed" or "detail" or "trace")
                    return StressOutputMode.Detailed;
            }

            return StressOutputMode.Summary;
        }

        /// <summary>
        /// Parses an integer option of the form --name=value.
        /// </summary>
        private static int ParseIntOption(string[] args, string prefix, int defaultValue)
        {
            foreach (var arg in args)
            {
                if (!arg.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    continue;

                string raw = arg.Substring(prefix.Length).Trim();

                if (int.TryParse(raw, out int value))
                    return value;
            }

            return defaultValue;
        }

        /// <summary>
        /// Parses an integer option of the form --name=value, returning null only
        /// when the user explicitly passes "null".
        /// </summary>
        private static int? ParseNullableIntOption(string[] args, string prefix, int? defaultValue)
        {
            foreach (var arg in args)
            {
                if (!arg.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    continue;

                string raw = arg.Substring(prefix.Length).Trim();

                if (string.Equals(raw, "null", StringComparison.OrdinalIgnoreCase))
                    return null;

                if (int.TryParse(raw, out int value))
                    return value;
            }

            return defaultValue;
        }

        #endregion

        #region Interactive prompts

        /// <summary>
        /// Asks whether the run should be normal solve or stress test.
        /// </summary>
        private static ExecutionMode AskExecutionOrKeepDefault(ExecutionMode current)
        {
            Console.Write($"Select execution [solve/stress] (Enter = {current}): ");
            string? input = Console.ReadLine()?.Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(input))
                return current;

            return input switch
            {
                "solve" or "run" or "normal" => ExecutionMode.Solve,
                "stress" or "stresstest" or "stress-test" => ExecutionMode.Stress,
                _ => current
            };
        }

        /// <summary>
        /// Asks for the solution strategy only in normal solve mode.
        /// This prompt should never be shown in stress mode.
        /// </summary>
        private static SolutionMode AskModeOrKeepDefault(SolutionMode current)
        {
            Console.Write($"Select mode [baseline/optimized] (Enter = {current}): ");
            string? input = Console.ReadLine()?.Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(input))
                return current;

            return input switch
            {
                "b" or "base" or "baseline" or "classic" => SolutionMode.Baseline,
                "o" or "opt" or "optimal" or "optimized" => SolutionMode.Optimized,
                _ => current
            };
        }

        /// <summary>
        /// Asks for input scale in solve mode.
        /// Solve mode may legitimately use Manual input.
        /// </summary>
        private static DataScale AskSolveScaleOrKeepDefault(DataScale current)
        {
            Console.Write($"Select input [manual/small/medium/high/custom] (Enter = {current}): ");
            string? input = Console.ReadLine()?.Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(input))
                return current;

            return input switch
            {
                "manual" or "stdin" => DataScale.Manual,
                "small" => DataScale.Small,
                "medium" => DataScale.Medium,
                "high" => DataScale.High,
                "custom" => DataScale.Custom,
                _ => current
            };
        }

        /// <summary>
        /// Asks for input scale in stress mode.
        /// Stress mode intentionally excludes Manual because stress requires
        /// generated/repeatable simulated cases.
        /// </summary>
        private static DataScale AskStressScaleOrKeepDefault(DataScale current)
        {
            DataScale effectiveDefault = current == DataScale.Manual
                ? DataScale.Small
                : current;

            Console.Write($"Select stress scale [small/medium/high/custom] (Enter = {effectiveDefault}): ");
            string? input = Console.ReadLine()?.Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(input))
                return effectiveDefault;

            return input switch
            {
                "small" => DataScale.Small,
                "medium" => DataScale.Medium,
                "high" => DataScale.High,
                "custom" => DataScale.Custom,
                _ => effectiveDefault
            };
        }

        /// <summary>
        /// Asks for the random seed used for deterministic simulated runs.
        ///
        /// Supported inputs:
        /// - Enter => keep current/default
        /// - null => unseeded/random behavior
        /// - integer => explicit deterministic seed
        /// </summary>
        private static int? AskSeedOrKeepDefault(int? current)
        {
            string currentDisplay = current.HasValue ? current.Value.ToString() : "null";

            Console.Write($"Seed [integer/null] (Enter = {currentDisplay}): ");
            string? input = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(input))
                return current;

            if (string.Equals(input, "null", StringComparison.OrdinalIgnoreCase))
                return null;

            if (int.TryParse(input, out int parsed))
                return parsed;

            return current;
        }

        /// <summary>
        /// Asks for the maximum number of stress iterations.
        ///
        /// Supported inputs:
        /// - Enter => keep current/default
        /// - null => unbounded stress loop
        /// - integer => explicit iteration cap
        /// </summary>
        private static int? AskStressIterationsOrKeepDefault(int? current)
        {
            string currentDisplay = current.HasValue ? current.Value.ToString() : "unbounded";

            Console.Write($"Stress iterations [integer/null] (Enter = {currentDisplay}): ");
            string? input = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(input))
                return current;

            if (string.Equals(input, "null", StringComparison.OrdinalIgnoreCase))
                return null;

            if (int.TryParse(input, out int parsed) && parsed >= 1)
                return parsed;

            return current;
        }

        /// <summary>
        /// Asks for the stress output mode.
        ///
        /// Meanings:
        /// - failure-only: print only on mismatch or completion
        /// - summary: print compact progress lines
        /// - detailed: print the generated case and both outputs
        /// </summary>
        private static StressOutputMode AskStressOutputOrKeepDefault(StressOutputMode current)
        {
            Console.Write($"Stress output [failure-only/summary/detailed] (Enter = {ToDisplay(current)}): ");
            string? input = Console.ReadLine()?.Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(input))
                return current;

            return input switch
            {
                "failure-only" or "failureonly" or "failure" => StressOutputMode.FailureOnly,
                "summary" => StressOutputMode.Summary,
                "detailed" or "detail" or "trace" => StressOutputMode.Detailed,
                _ => current
            };
        }

        /// <summary>
        /// Asks how often stress progress should be printed.
        ///
        /// Example:
        /// - 1   => print every iteration
        /// - 100 => print every 100 iterations
        ///
        /// Important:
        /// - This controls frequency only.
        /// - Detail depth is controlled by StressOutput.
        /// </summary>
        private static int AskStressPrintEveryOrKeepDefault(int current)
        {
            Console.Write($"Stress print every [integer >= 1] (Enter = {current}): ");
            string? input = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(input))
                return current;

            if (int.TryParse(input, out int parsed) && parsed >= 1)
                return parsed;

            return current;
        }

        /// <summary>
        /// Asks whether telemetry should be enabled.
        /// </summary>
        private static bool AskTelemetryOrKeepDefault(bool current)
        {
            Console.Write($"Telemetry enabled? [y/n] (Enter = {(current ? "y" : "n")}): ");
            string? input = Console.ReadLine()?.Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(input))
                return current;

            return input switch
            {
                "y" or "yes" or "on" => true,
                "n" or "no" or "off" => false,
                _ => current
            };
        }

        #endregion

        #region UI

        /// <summary>
        /// Prints the execution header.
        ///
        /// Solve mode:
        /// - shows SolutionMode
        ///
        /// Stress mode:
        /// - hides SolutionMode because stress compares baseline vs optimized directly
        /// - shows seed, iteration cap, output mode and print frequency
        /// </summary>
        private static void PrintHeader(string idDisplay, string title, string description)
        {
            Console.WriteLine($"Exercise #{idDisplay}: {title}");
            Console.WriteLine($"Execution: {RunContext.Execution}");

            if (RunContext.Execution == ExecutionMode.Solve)
            {
                Console.WriteLine($"Mode: {RunContext.Mode}");
            }

            Console.WriteLine($"Scale: {RunContext.Scale}");
            Console.WriteLine($"Telemetry: {(RunContext.TelemetryEnabled ? "ON" : "OFF")}");

            if (RunContext.Execution == ExecutionMode.Stress)
            {
                Console.WriteLine($"Seed: {(RunContext.Seed.HasValue ? RunContext.Seed.Value.ToString() : "null")}");
                Console.WriteLine($"Stress iterations: {(RunContext.StressIterations.HasValue ? RunContext.StressIterations.Value.ToString() : "unbounded")}");
                Console.WriteLine($"Stress output: {ToDisplay(RunContext.StressOutput)}");
                Console.WriteLine($"Stress print every: {RunContext.StressPrintEvery}");
            }

            Console.WriteLine("Description: " + description);
            Console.WriteLine(new string('-', 60));
        }

        /// <summary>
        /// Converts a stress output mode to a user-friendly display label.
        /// </summary>
        private static string ToDisplay(StressOutputMode mode)
        {
            return mode switch
            {
                StressOutputMode.FailureOnly => "FailureOnly",
                StressOutputMode.Summary => "Summary",
                StressOutputMode.Detailed => "Detailed",
                _ => mode.ToString()
            };
        }

        #endregion
    }
}