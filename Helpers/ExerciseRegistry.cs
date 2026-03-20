using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using DsaPractice.Exercises;

namespace DsaPractice.Runtime
{
    /// <summary>
    /// Discovers and indexes all exercises in the current assembly.
    ///
    /// Key goals:
    /// - No manual registration in Program.cs (reflection-based discovery).
    /// - Resolve exercises by normalized numeric id (e.g., "1" == "001").
    /// - Instantiate only when needed (lazy creation).
    ///
    /// Naming convention (recommended):
    /// - Exercise class name: <c>_###_Name</c> (e.g., <c>_001_SumOfTwoNumbers</c>)
    /// - Exercise Id: derived from the type name using Utils.GetExerciseIdFromType(type).
    ///
    /// Notes:
    /// - To show a nice interactive menu (Title/Description), the registry can optionally
    ///   instantiate each exercise once to read metadata. This is controlled by <see cref="MenuMetadataMode"/>.
    ///
    /// Design summary:
    /// - The registry is built once at startup:
    ///     * Discover exercise types via reflection.
    ///     * Convert them into lightweight descriptors.
    ///     * Index them by a normalized numeric id for O(1) resolution.
    /// - Exercises are created only when the user selects one (unless the menu is configured
    ///   to instantiate for metadata).
    ///
    /// Failure modes / constraints:
    /// - Only public, concrete exercise types implementing <see cref="IExercise"/> are discovered.
    /// - Types must have a public parameterless constructor.
    /// - Duplicate ids after normalization cause an exception (fail-fast).
    /// </summary>
    public sealed class ExerciseRegistry
    {
        #region Nested types

        /// <summary>
        /// Defines how the menu obtains exercise metadata (Title/Description).
        ///
        /// Performance vs UX trade-off:
        /// - TypeNameOnly: strictly lazy; the menu prints only Id + type name.
        /// - InstantiateForMenu: creates each exercise once for a friendly menu (Title).
        /// </summary>
        public enum MenuMetadataMode
        {
            /// <summary>
            /// Do not instantiate exercises when printing the menu.
            /// Menu will display only Id + type name.
            /// Fastest and strictly lazy.
            /// </summary>
            TypeNameOnly = 0,

            /// <summary>
            /// Instantiate each exercise once to read Title/Description for the menu.
            /// This is still lightweight for small sets and improves UX.
            /// </summary>
            InstantiateForMenu = 1
        }

        /// <summary>
        /// Immutable descriptor for an exercise type discovered via reflection.
        ///
        /// Stored data:
        /// - NumericId: normalized integer id used for selection ("001" -> 1).
        /// - IdDisplay: consistent, padded id string to display in the menu.
        /// - Type: concrete CLR type used for lazy instantiation.
        /// </summary>
        private sealed class ExerciseDescriptor
        {
            public required int NumericId { get; init; }
            public required string IdDisplay { get; init; }
            public required Type Type { get; init; }
        }

        #endregion

        #region Fields

        /// <summary>
        /// Immutable list of discovered exercises.
        /// Used for menu printing and enumeration.
        /// </summary>
        private readonly IReadOnlyList<ExerciseDescriptor> _descriptors;

        /// <summary>
        /// Index for O(1) exercise resolution by normalized numeric id.
        /// </summary>
        private readonly IReadOnlyDictionary<int, ExerciseDescriptor> _byNumericId;

        #endregion

        #region Properties

        /// <summary>
        /// Controls whether the interactive menu should instantiate exercises
        /// to display Title/Description.
        ///
        /// Default: InstantiateForMenu (best UX for small exercise sets).
        /// </summary>
        public MenuMetadataMode MenuMode { get; set; } = MenuMetadataMode.InstantiateForMenu;

        /// <summary>
        /// True if at least one exercise was discovered.
        /// </summary>
        public bool HasExercises => _descriptors.Count > 0;

        /// <summary>
        /// Returns all discovered numeric ids in ascending order.
        /// </summary>
        public IEnumerable<int> NumericIds => _descriptors.Select(d => d.NumericId).OrderBy(x => x);

        #endregion

        #region Constructor

        /// <summary>
        /// Creates a registry by scanning the executing assembly for public concrete types
        /// implementing <see cref="IExercise"/> with a public parameterless constructor.
        ///
        /// Notes:
        /// - This only discovers/types and indexes them.
        /// - Exercises are not instantiated here (unless later requested by menu mode).
        /// </summary>
        public ExerciseRegistry()
        {
            _descriptors = DiscoverDescriptors();
            _byNumericId = BuildIndex(_descriptors);
        }

        #endregion

        #region Public API

        /// <summary>
        /// Creates (instantiates) the exercise with the given numeric id.
        ///
        /// Instantiation strategy:
        /// - Always creates a new instance (no caching).
        /// - Keeps execution isolated and prevents shared mutable state.
        /// </summary>
        /// <param name="numericId">Normalized numeric id (e.g., 1 for "001").</param>
        /// <returns>A new instance of the requested exercise.</returns>
        /// <exception cref="KeyNotFoundException">If the id is not found.</exception>
        public IExercise CreateByNumericId(int numericId)
        {
            if (!_byNumericId.TryGetValue(numericId, out var desc))
                throw new KeyNotFoundException($"Exercise '{numericId}' not found.");

            return (IExercise)Activator.CreateInstance(desc.Type)!;
        }

        /// <summary>
        /// Checks whether an exercise exists for the given numeric id.
        /// </summary>
        public bool Contains(int numericId) => _byNumericId.ContainsKey(numericId);

        /// <summary>
        /// Gets a display-friendly Id (zero-padded) for a numeric id.
        ///
        /// If not found, falls back to <c>numericId.ToString()</c>.
        /// </summary>
        public string GetIdDisplay(int numericId)
        {
            if (!_byNumericId.TryGetValue(numericId, out var desc))
                return numericId.ToString();

            return desc.IdDisplay;
        }

        /// <summary>
        /// Prints an interactive menu of available exercises.
        ///
        /// Output:
        /// - Always prints the display id.
        /// - Prints either type name (TypeNameOnly) or Title (InstantiateForMenu).
        ///
        /// Important:
        /// - InstantiateForMenu will instantiate each exercise once to read metadata.
        /// - This does not "run" exercises; it is only for menu UX.
        /// </summary>
        public void PrintMenu()
        {
            Console.WriteLine("Available exercises:");

            foreach (var desc in _descriptors.OrderBy(d => d.NumericId))
            {
                if (MenuMode == MenuMetadataMode.TypeNameOnly)
                {
                    Console.WriteLine($"  {desc.IdDisplay} - {desc.Type.Name}");
                    continue;
                }

                // Instantiate only for menu metadata (optional).
                var ex = (IExercise)Activator.CreateInstance(desc.Type)!;
                Console.WriteLine($"  {desc.IdDisplay} - {ex.Title}");
            }

            Console.WriteLine();
            Console.WriteLine("Run with:  dotnet run -- <id>");
            Console.WriteLine("Examples:  dotnet run -- 1");
            Console.WriteLine("           dotnet run -- 001");
            Console.WriteLine();
        }

        #endregion

        #region Discovery / Indexing

        /// <summary>
        /// Discovers exercise types and converts them into <see cref="ExerciseDescriptor"/> instances.
        ///
        /// Discovery filters:
        /// - public
        /// - concrete (not abstract, not interface)
        /// - assignable to <see cref="IExercise"/>
        /// - has a public parameterless constructor
        ///
        /// Id derivation:
        /// - Uses <c>Utils.GetExerciseIdFromType(t)</c> (type name convention).
        /// - Normalizes using <see cref="ExerciseSelection.TryNormalizeId"/> to ensure
        ///   "1" == "001" == "--001".
        /// </summary>
        private static IReadOnlyList<ExerciseDescriptor> DiscoverDescriptors()
        {
            var asm = Assembly.GetExecutingAssembly();

            var types = asm.GetTypes()
                .Where(t =>
                    t is { IsAbstract: false, IsInterface: false, IsPublic: true } &&
                    typeof(IExercise).IsAssignableFrom(t) &&
                    t.GetConstructor(Type.EmptyTypes) != null)
                .ToList();

            var list = new List<ExerciseDescriptor>(types.Count);

            foreach (var t in types)
            {
                // Derive id from type name convention (_###_Name).
                var idStr = Utils.GetExerciseIdFromType(t);
                if (!ExerciseSelection.TryNormalizeId(idStr, out var numericId))
                    continue;

                // Choose a consistent display format:
                // - pad to at least 3 digits
                // - but preserve longer ids if you later adopt 0001/00012, etc.
                var width = Math.Max(3, idStr.Length);
                var idDisplay = numericId.ToString().PadLeft(width, '0');

                list.Add(new ExerciseDescriptor
                {
                    NumericId = numericId,
                    IdDisplay = idDisplay,
                    Type = t
                });
            }

            return list;
        }

        /// <summary>
        /// Builds an index of descriptors by numeric id.
        ///
        /// Fail-fast behavior:
        /// - If two types normalize to the same numeric id, an exception is thrown.
        /// - This prevents ambiguous selection at runtime.
        /// </summary>
        private static IReadOnlyDictionary<int, ExerciseDescriptor> BuildIndex(IReadOnlyList<ExerciseDescriptor> descriptors)
        {
            var dict = new Dictionary<int, ExerciseDescriptor>();

            foreach (var d in descriptors)
            {
                if (dict.ContainsKey(d.NumericId))
                {
                    throw new InvalidOperationException(
                        $"Duplicate exercise numeric id '{d.NumericId}'. Ensure exercise ids are unique after normalization.");
                }

                dict[d.NumericId] = d;
            }

            return dict;
        }

        #endregion
    }
}