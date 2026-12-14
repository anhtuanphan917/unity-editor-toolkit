namespace AnhTuanPhan.EditorToolkit
{
    public static class FileSizeFormatter
    {
        private const double BYTES_PER_KILOBYTE = 1024d;
        private static readonly string[] UNITS = { "B", "KB", "MB", "GB" };

        /// <summary>Formats a byte count for display, e.g. 1536 → "1.5 KB".</summary>
        public static string Format(long bytes)
        {
            double size = bytes;
            int unitIndex = 0;

            while (size >= BYTES_PER_KILOBYTE && unitIndex < UNITS.Length - 1)
            {
                size /= BYTES_PER_KILOBYTE;
                unitIndex++;
            }

            string format = unitIndex == 0 ? "0" : "0.#";
            return size.ToString(format, System.Globalization.CultureInfo.InvariantCulture) + " " + UNITS[unitIndex];
        }
    }
}
