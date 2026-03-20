namespace DsaPractice.Runtime
{
    /// <summary>
    /// Standardized data sizes / input origins for exercises.
    ///
    /// Usage guidelines:
    /// - Manual: read from stdin.
    /// - Small/Medium/High: generated datasets with project-wide meaning.
    /// - Custom: exercise-defined deterministic edge case(s).
    ///
    /// Notes:
    /// - This enum describes how input is obtained or how large it is.
    /// - It does NOT imply whether the run is normal solve or stress test.
    ///   That responsibility belongs to <see cref="ExecutionMode"/>.
    /// </summary>
    public enum DataScale
    {
        /// <summary>
        /// Read tokens from standard input.
        /// </summary>
        Manual = 0,

        /// <summary>
        /// Small simulated input.
        /// Project convention: usually intended for quick debug runs.
        /// </summary>
        Small = 1,

        /// <summary>
        /// Medium simulated input.
        /// Project convention: useful for observing behavior without being too slow.
        /// </summary>
        Medium = 2,

        /// <summary>
        /// High simulated input.
        /// Intended to stress optimized solutions. Baseline implementations may be too slow.
        /// </summary>
        High = 3,

        /// <summary>
        /// Exercise-defined deterministic scenario, usually an edge case or regression case.
        /// </summary>
        Custom = 4
    }
}