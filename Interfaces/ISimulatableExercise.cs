using DsaPractice.Runtime;

namespace DsaPractice.Exercises
{
    /// <summary>
    /// Optional capability for exercises that can generate their own input tokens.
    ///
    /// Purpose:
    /// - Standardize simulated-input generation across exercises.
    /// - Allow the same parsing/validation pipeline used for stdin to also be used
    ///   for generated test cases.
    ///
    /// Notes:
    /// - Tokens must match the exact format expected from stdin.
    /// - This is especially useful for small/medium/high/custom runs.
    /// </summary>
    public interface ISimulatableExercise
    {
        /// <summary>
        /// Builds tokens in the same format the exercise expects from standard input.
        /// </summary>
        /// <param name="scale">
        /// Requested input profile or data size.
        /// </param>
        /// <returns>
        /// Tokens representing a valid input instance for the exercise.
        /// </returns>
        string[] BuildSimulatedTokens(DataScale scale);
    }
}