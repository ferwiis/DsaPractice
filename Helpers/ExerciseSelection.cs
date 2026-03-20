using System;
using System.Linq;

namespace DsaPractice.Runtime
{
    /// <summary>
    /// Centralizes exercise selection logic (CLI args vs interactive prompt).
    /// Also normalizes ids so "1" == "001" == "--001".
    ///
    /// Responsibilities:
    /// - Decide selection mode:
    ///     1) CLI selection when args[0] exists
    ///     2) Interactive selection when no args are provided
    /// - Normalize id formats to a numeric id (digits-only parsing).
    /// - Resolve the exercise through <see cref="ExerciseRegistry"/> (source of truth).
    /// - Provide a structured result containing metadata (Title/Description).
    ///
    /// Design notes:
    /// - Selection does not know about reflection; it delegates discovery to the registry.
    /// - Exercises remain lazy: only the selected exercise is instantiated to read metadata.
    /// </summary>
    public static class ExerciseSelection
    {
        #region Selection result

        /// <summary>
        /// Outcome of resolving an exercise selection.
        ///
        /// Found == true:
        /// - ExerciseNumericId is valid
        /// - ExerciseIdDisplay, ExerciseTitle, ExerciseDescription are populated
        ///
        /// Found == false:
        /// - ErrorMessage contains the reason (invalid input, not found, empty selection, etc.)
        /// </summary>
        public readonly struct SelectionResult
        {
            public bool Found { get; init; }
            public int ExerciseNumericId { get; init; }
            public string ExerciseIdDisplay { get; init; }
            public string ExerciseTitle { get; init; }
            public string ExerciseDescription { get; init; }
            public string? ErrorMessage { get; init; }
        }

        #endregion

        #region Public API

        /// <summary>
        /// Resolves which exercise to run.
        ///
        /// Flow:
        /// 1) CLI mode (args provided):
        ///    - Normalize args[0] into a numeric id
        ///    - Resolve via registry
        ///
        /// 2) Interactive mode (no args):
        ///    - Print menu
        ///    - Read input
        ///    - Extract likely id token if the user pasted a full command
        ///    - Normalize and resolve via registry
        ///
        /// Failure behavior:
        /// - Returns Found=false with a readable ErrorMessage.
        /// - Does not throw for invalid input (only the registry may throw on misconfiguration like duplicate ids).
        /// </summary>
        public static SelectionResult Resolve(ExerciseRegistry registry, string[] args)
        {
            // Direct mode: dotnet run -- 001
            if (args.Length > 0 && !string.IsNullOrWhiteSpace(args[0]))
            {
                var raw = args[0].Trim();
                if (!TryNormalizeId(raw, out var id))
                {
                    return new SelectionResult
                    {
                        Found = false,
                        ErrorMessage = $"Invalid exercise id '{raw}'."
                    };
                }

                return ResolveById(registry, id);
            }

            // Interactive mode.
            registry.PrintMenu();
            Console.Write("Select exercise id: ");
            var input = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(input))
            {
                return new SelectionResult
                {
                    Found = false,
                    ErrorMessage = "No exercise selected."
                };
            }

            // If user pasted the whole command, extract a likely token.
            input = ExtractLikelyIdToken(input);

            if (!TryNormalizeId(input, out var selectedId))
            {
                return new SelectionResult
                {
                    Found = false,
                    ErrorMessage = $"Invalid selection '{input}'."
                };
            }

            return ResolveById(registry, selectedId);
        }

        /// <summary>
        /// Normalizes an id by extracting digits and parsing them as an integer.
        ///
        /// Examples:
        /// - "001" → 1
        /// - "1" → 1
        /// - "--001" → 1
        /// - "dotnet run -- 001" (tokenized elsewhere) → "001" → 1
        ///
        /// Notes:
        /// - Returns false if no digits exist in the input.
        /// - Accepts numericId >= 0 (0 is allowed by this method).
        /// </summary>
        public static bool TryNormalizeId(string raw, out int numericId)
        {
            numericId = default;

            if (string.IsNullOrWhiteSpace(raw))
                return false;

            var digits = new string(raw.Where(char.IsDigit).ToArray());
            if (digits.Length == 0)
                return false;

            return int.TryParse(digits, out numericId) && numericId >= 0;
        }

        #endregion

        #region Helpers

        /// <summary>
        /// Resolves an existing exercise by numeric id, returning metadata for UI purposes.
        ///
        /// Notes:
        /// - Instantiates only the selected exercise (keeps runtime lazy).
        /// - If the id doesn't exist in registry, returns Found=false.
        /// </summary>
        private static SelectionResult ResolveById(ExerciseRegistry registry, int numericId)
        {
            if (!registry.Contains(numericId))
            {
                return new SelectionResult
                {
                    Found = false,
                    ErrorMessage = $"Exercise '{numericId}' not found."
                };
            }

            // Instantiate only the selected exercise to read metadata.
            var ex = registry.CreateByNumericId(numericId);

            return new SelectionResult
            {
                Found = true,
                ExerciseNumericId = numericId,
                ExerciseIdDisplay = registry.GetIdDisplay(numericId),
                ExerciseTitle = ex.Title,
                ExerciseDescription = ex.Description
            };
        }

        /// <summary>
        /// Extracts the most likely token that contains digits from user input.
        ///
        /// Motivation:
        /// - Users sometimes paste full commands like:
        ///   "dotnet run -- 001"
        /// - This helper selects the last token containing digits, which usually is the id.
        /// </summary>
        private static string ExtractLikelyIdToken(string input)
        {
            var tokens = input.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length == 0) return input;

            // Prefer last token containing digits.
            for (int i = tokens.Length - 1; i >= 0; i--)
            {
                if (tokens[i].Any(char.IsDigit))
                    return tokens[i];
            }

            return input;
        }

        #endregion
    }
}