namespace DsaPractice.Exercises
{
    /// <summary>
    /// Contract implemented by every exercise in the runner.
    ///
    /// Design goals:
    /// - Keep the public surface minimal.
    /// - Let each exercise own its own parsing, validation and solving pipeline.
    /// - Let the launcher interact with all exercises uniformly.
    /// </summary>
    public interface IExercise
    {
        /// <summary>
        /// Exercise identifier (e.g., "002").
        /// Usually derived from the class naming convention.
        /// </summary>
        string Id { get; }

        /// <summary>
        /// Short title shown in menus and headers.
        /// </summary>
        string Title { get; }

        /// <summary>
        /// Problem statement or summary shown by the launcher in practice mode.
        /// </summary>
        string Description { get; }

        /// <summary>
        /// Executes the exercise according to the current global runtime context.
        /// </summary>
        void Run();
    }
}