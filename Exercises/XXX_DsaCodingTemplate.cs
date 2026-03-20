// using System;
// using DsaPractice.Runtime;

// namespace DsaPractice.Exercises
// {
//     /// <summary>
//     /// DsaCodingTemplate — Exercise XXX.
//     ///
//     /// TEMPLATE PURPOSE:
//     /// - Serve as a reusable, consistent skeleton for new DSA exercises.
//     /// - Enforce a clean pipeline: Parse → Validate → Solve → Print.
//     /// - Keep the "pure logic" entry point isolated from I/O.
//     /// - Optionally route between Baseline vs Optimized solutions using <see cref="RunContext.Mode"/>.
//     ///
//     /// HOW TO USE:
//     /// 1) Copy this file and rename it: <c>XXX_YourExerciseName.cs</c>
//     /// 2) Rename the class: <c>_XXX_YourExerciseName</c> (must follow naming convention)
//     /// 3) Update Title + Description.
//     /// 4) Implement SolveBaseline / SolveOptimized (or only Optimized).
//     ///
//     /// NOTES:
//     /// - The exercise Id is derived from the class name via <see cref="Utils.GetExerciseIdFromType(Type)"/>.
//     /// - For autograders, printing extra text (errors/headers) may break expected output.
//     ///   In that case, remove local error prints or handle them at the launcher level.
//     /// </summary>
//     public sealed class _XXX_DsaCodingTemplate : IExercise
//     {
//         #region Metadata

//         /// <summary>
//         /// Exercise identifier derived from type name convention:
//         /// _###_Name (e.g., _002_MaximumPairwiseProduct → "002").
//         /// Cached as static readonly to keep it immutable at runtime.
//         /// </summary>
//         private static readonly string _id = Utils.GetExerciseIdFromType(typeof(_XXX_DsaCodingTemplate));

//         /// <summary>
//         /// Exercise identifier (e.g., "002").
//         /// </summary>
//         public string Id => _id;

//         /// <summary>
//         /// Short title for the exercise.
//         /// </summary>
//         public string Title => "XXX - Title";

//         /// <summary>
//         /// Problem statement displayed by the launcher (practice mode).
//         /// Use raw string literals (C# 11+) for readability.
//         /// </summary>
//         public string Description => """
//         XXX - Problem description.

//         Input:
//           XXX

//         Output:
//           XXX
//         """;

//         #endregion

//         #region Public API

//         /// <summary>
//         /// Executes the exercise using the standard pipeline:
//         /// Parse → Validate → Solve → Print.
//         /// </summary>
//         public void Run()
//         {
//             // 1) Parse
//             var tokens = Utils.ReadTokens();

//             // 2) Validate + parse the input into a strongly typed model.
//             if (!TryParseInput(tokens, out var input, out var error))
//             {
//                 // NOTE: Printing errors is fine for local practice,
//                 // but can break autograder output expectations.
//                 Console.WriteLine(error);
//                 return;
//             }

//             // 3) Solve (single, consistent entry point)
//             var result = Solve(input);

//             // 4) Print
//             Print(result);
//         }

//         #endregion

//         #region Input parsing / validation

//         /// <summary>
//         /// Strongly-typed input model for the exercise.
//         /// Replace/extend fields based on the problem statement.
//         /// </summary>
//         private readonly struct InputModel
//         {
//             /// <summary>
//             /// Example payload: an array of numbers (common for many problems).
//             /// Replace with your real fields.
//             /// </summary>
//             public readonly long[] Numbers;

//             public InputModel(long[] numbers)
//             {
//                 Numbers = numbers;
//             }
//         }

//         /// <summary>
//         /// Parses and validates the raw token input into an <see cref="InputModel"/>.
//         ///
//         /// TEMPLATE NOTE:
//         /// - This method currently expects:
//         ///   tokens[0] = n
//         ///   tokens[1..n] = n integers (non-negative)
//         /// - Adjust this logic to match the actual problem input format.
//         /// </summary>
//         /// <param name="tokens">Tokens read from stdin.</param>
//         /// <param name="input">Parsed input model (if successful).</param>
//         /// <param name="error">Error message describing what failed (if any).</param>
//         /// <returns>True if parsing/validation succeeds; otherwise false.</returns>
//         private static bool TryParseInput(string[] tokens, out InputModel input, out string error)
//         {
//             input = default;
//             error = string.Empty;

//             if (tokens == null || tokens.Length == 0)
//             {
//                 error = "Invalid input. Expected: n followed by n integers.";
//                 return false;
//             }

//             if (!int.TryParse(tokens[0], out var n))
//             {
//                 error = "Invalid input. 'n' must be an integer.";
//                 return false;
//             }

//             if (n < 1)
//             {
//                 error = "Invalid input. 'n' must be >= 1.";
//                 return false;
//             }

//             if (tokens.Length < n + 1)
//             {
//                 error = $"Invalid input. Expected {n} integers after n.";
//                 return false;
//             }

//             var arr = new long[n];
//             for (int i = 0; i < n; i++)
//             {
//                 if (!long.TryParse(tokens[i + 1], out var x))
//                 {
//                     error = $"Invalid input. Element #{i + 1} is not an integer.";
//                     return false;
//                 }

//                 // TEMPLATE: keep/remove based on constraints (e.g., allow negatives).
//                 if (x < 0)
//                 {
//                     error = $"Invalid input. Element #{i + 1} must be non-negative.";
//                     return false;
//                 }

//                 arr[i] = x;
//             }

//             input = new InputModel(arr);
//             return true;
//         }

//         #endregion

//         #region Core Logic

//         /// <summary>
//         /// Single entry point for solving the problem (pure logic, no I/O).
//         ///
//         /// Mode routing:
//         /// - Baseline: a straightforward approach (often slower, useful for learning).
//         /// - Optimized: an improved approach (typically expected in interviews).
//         ///
//         /// This method intentionally delegates implementation details to:
//         /// - <see cref="SolveBaseline(InputModel)"/>
//         /// - <see cref="SolveOptimized(InputModel)"/>
//         /// </summary>
//         /// <param name="input">Parsed input model.</param>
//         /// <returns>Problem result (placeholder type: long).</returns>
//         private static long Solve(InputModel input)
//         {
//             return RunContext.Mode switch
//             {
//                 SolutionMode.Baseline  => SolveBaseline(input),
//                 SolutionMode.Optimized => SolveOptimized(input),
//                 _                      => SolveOptimized(input)
//             };
//         }

//         /// <summary>
//         /// Baseline implementation placeholder.
//         ///
//         /// TEMPLATE NOTE:
//         /// - Use this for a first-pass, correctness-focused solution.
//         /// - Complexity is typically worse than optimized (e.g., O(n^2)).
//         /// </summary>
//         private static long SolveBaseline(InputModel input)
//         {
//             throw new NotImplementedException("Baseline solution not implemented yet.");
//         }

//         /// <summary>
//         /// Optimized implementation placeholder.
//         ///
//         /// TEMPLATE NOTE:
//         /// - Use this for the final interview-ready solution.
//         /// - Prefer linear / near-linear approaches when possible.
//         /// </summary>
//         private static long SolveOptimized(InputModel input)
//         {
//             throw new NotImplementedException("Optimized solution not implemented yet.");
//         }

//         /// <summary>
//         /// Prints the final result to stdout.
//         /// Keep output minimal for autograders.
//         /// </summary>
//         /// <param name="value">Value to print.</param>
//         private static void Print(long value) => Console.WriteLine(value);

//         #endregion
//     }
// }