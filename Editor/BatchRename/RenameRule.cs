using System;
using System.Collections.Generic;
using System.Globalization;

namespace AnhTuanPhan.EditorToolkit.BatchRename
{
    /// <summary>
    /// Pure rename logic: find/replace, then prefix/suffix, then optional numbering.
    /// Kept free of Unity APIs so the preview and the tests use exactly the same code as the real rename.
    /// </summary>
    public sealed class RenameRule
    {
        // Characters rejected by Windows, macOS or Unity's asset database in file names.
        private static readonly char[] INVALID_NAME_CHARS = { '/', '\\', ':', '*', '?', '"', '<', '>', '|' };

        public string Find { get; set; } = string.Empty;
        public string Replace { get; set; } = string.Empty;
        public string Prefix { get; set; } = string.Empty;
        public string Suffix { get; set; } = string.Empty;
        public bool UseNumbering { get; set; }
        public int StartNumber { get; set; } = 1;
        public int NumberPadding { get; set; } = 2;
        public string NumberSeparator { get; set; } = "_";

        /// <param name="index">0-based position of the item in the rename order.</param>
        public string Apply(string originalName, int index)
        {
            string result = originalName ?? string.Empty;

            if (!string.IsNullOrEmpty(Find))
            {
                result = result.Replace(Find, Replace ?? string.Empty);
            }

            result = Prefix + result + Suffix;

            if (UseNumbering)
            {
                int number = StartNumber + index;
                string paddedNumber = number.ToString(CultureInfo.InvariantCulture).PadLeft(Math.Max(0, NumberPadding), '0');
                result = result + NumberSeparator + paddedNumber;
            }

            return result;
        }

        public static bool IsValidName(string name)
        {
            return !string.IsNullOrWhiteSpace(name) && name.IndexOfAny(INVALID_NAME_CHARS) < 0;
        }

        /// <summary>Returns names that appear more than once (case-insensitive, like most file systems).</summary>
        public static HashSet<string> FindDuplicates(IEnumerable<string> names)
        {
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var duplicates = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (string name in names)
            {
                if (!seen.Add(name))
                {
                    duplicates.Add(name);
                }
            }

            return duplicates;
        }
    }
}
