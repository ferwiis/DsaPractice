using System;
using System.Text.RegularExpressions;

namespace DsaPractice.Exercises
{
    /// <summary>
    /// Shared utilities for console-based DSA exercises.
    ///
    /// Primary goals:
    /// - Standardize token reading from stdin.
    /// - Provide small reusable parsing helpers.
    /// - Derive exercise metadata from type naming conventions.
    ///
    /// Naming convention:
    /// - Exercise class names should follow: _###_Name
    ///   Example: _002_MaximumPairwiseProduct
    /// </summary>
    internal static class Utils
    {
        #region Constants

        /// <summary>
        /// Default separators used to tokenize standard input.
        /// </summary>
        private static readonly char[] DefaultSeparators = { ' ', '\n', '\r', '\t' };

        /// <summary>
        /// Regex used to extract the numeric exercise id from the type name.
        /// Supports names like:
        /// - _002_MaximumPairwiseProduct
        /// - 002_MaximumPairwiseProduct
        /// </summary>
        private static readonly Regex ExerciseIdRegex =
            new(@"^_?(?<id>\d{3,})_", RegexOptions.Compiled);

        #endregion

        #region Token reading

        /// <summary>
        /// Reads the full standard input and tokenizes it using whitespace separators.
        /// This mirrors the input style of many online judges.
        /// </summary>
        public static string[] ReadTokens()
        {
            return Console.In.ReadToEnd()
                .Split(DefaultSeparators, StringSplitOptions.RemoveEmptyEntries);
        }

        #endregion

        #region Parsing helpers

        /// <summary>
        /// Attempts to parse two integers from a token array.
        /// Useful for small introductory exercises.
        /// </summary>
        public static bool TryParseTwoInts(string[] tokens, out int a, out int b, out string? error)
        {
            a = default;
            b = default;
            error = null;

            if (tokens == null || tokens.Length < 2)
            {
                error = "Error: expected two integers as input.";
                return false;
            }

            if (!int.TryParse(tokens[0], out a) || !int.TryParse(tokens[1], out b))
            {
                error = "Error: input must be valid integers.";
                return false;
            }

            return true;
        }

        #endregion

        #region Exercise metadata

        /// <summary>
        /// Extracts the exercise id from an exercise type name.
        ///
        /// Expected convention:
        /// - _###_Name
        /// Example:
        /// - _002_MaximumPairwiseProduct -> "002"
        /// </summary>
        public static string GetExerciseIdFromType(Type type)
        {
            if (type is null)
                throw new ArgumentNullException(nameof(type));

            var match = ExerciseIdRegex.Match(type.Name);

            if (!match.Success)
            {
                throw new InvalidOperationException(
                    $"Exercise type '{type.Name}' does not follow '_###_Name'. Example: _001_SumOfTwoNumbers");
            }

            return match.Groups["id"].Value;
        }

        #endregion
    }
}