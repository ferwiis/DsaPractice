using System;
using DsaPractice.Runtime;

namespace DsaPractice.Exercises
{
    /// <summary>
    /// Exercise 001 — Sum of Two Numbers (A+B).
    ///
    /// Reads two integers from stdin and prints their sum to stdout.
    ///
    /// Input:
    /// - Two integers a and b, separated by whitespace (space/newline).
    ///
    /// Output:
    /// - a + b
    ///
    /// NOTES:
    /// - This implementation follows a structured pipeline:
    ///   Parse → Validate → Solve → Print.
    /// - The launcher (Program.cs) configures a global <see cref="SolutionMode"/>
    ///   via <see cref="RunContext.Mode"/> to select the strategy.
    /// - For autograders, printing extra text (errors/headers) may break expected output.
    ///   In that case, you should remove error prints or handle them at the launcher level.
    /// </summary>
    public sealed class _001_SumOfTwoNumbers : IExercise
    {
        #region Metadata

        /// <summary>
        /// Exercise identifier derived from type name convention:
        /// _###_Name (e.g., _001_SumOfTwoNumbers → "001").
        /// Cached as static readonly to keep it immutable at runtime.
        /// </summary>
        private static readonly string _id = Utils.GetExerciseIdFromType(typeof(_001_SumOfTwoNumbers));

        /// <summary>
        /// Exercise identifier (e.g., "001").
        /// </summary>
        public string Id => _id;

        /// <summary>
        /// Short title for the exercise.
        /// </summary>
        public string Title => "Sum of Two Numbers (A+B)";

        /// <summary>
        /// Problem statement displayed by the launcher (practice mode).
        /// </summary>
        public string Description =>
            "Read two integers from standard input and print their sum.\n" +
            "Input: a b (space/newline separated)\n" +
            "Output: a + b";

        #endregion

        #region Public API

        /// <summary>
        /// Executes the exercise using the standard pipeline:
        /// Parse → Validate → Solve → Print.
        ///
        /// Design rule (your convention):
        /// - The only entry point for the "solution logic" is <see cref="Solve(int, int)"/>.
        /// - Strategy selection (baseline vs optimized) is handled inside Solve, not in Run.
        /// </summary>
        public void Run()
        {
            // 1) Parse
            var tokens = Utils.ReadTokens();

            // 2) Validate (+ parse ints)
            if (!Utils.TryParseTwoInts(tokens, out int a, out int b, out var error))
            {
                // NOTE: Printing errors is fine for local practice,
                // but can break autograder output expectations.
                Console.WriteLine(error);
                return;
            }

            // 3) Solve (single, consistent entry point)
            int result = Solve(a, b);

            // 4) Print
            Print(result);
        }

        #endregion

        #region Core Logic

        /// <summary>
        /// Single entry point for solving the problem (pure logic, no I/O).
        ///
        /// Mode routing:
        /// - Reads <see cref="RunContext.Mode"/> set by the launcher.
        /// - Dispatches to the corresponding implementation method.
        ///
        /// Notes:
        /// - For this exercise (A+B), both strategies are identical (O(1)).
        /// - The structure is preserved for consistency across exercises.
        /// </summary>
        /// <param name="a">First integer.</param>
        /// <param name="b">Second integer.</param>
        /// <returns>Sum of a and b.</returns>
        private static int Solve(int a, int b)
        {
            return RunContext.Mode switch
            {
                SolutionMode.Baseline  => SolveBaseline(a, b),
                SolutionMode.Optimized => SolveOptimized(a, b),
                _                      => SolveOptimized(a, b)
            };
        }

        /// <summary>
        /// Baseline implementation (typically the most straightforward approach).
        /// </summary>
        private static int SolveBaseline(int a, int b) => a + b;

        /// <summary>
        /// Optimized implementation (preferred default).
        ///
        /// For A+B, optimized is identical to baseline.
        /// </summary>
        private static int SolveOptimized(int a, int b) => a + b;

        /// <summary>
        /// Prints the final result to stdout.
        /// </summary>
        private static void Print(int value) => Console.WriteLine(value);

        #endregion
    }
}