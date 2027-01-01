namespace Report_Generator_Builder_with_director_pattern.Builders
{
    internal sealed class ReportParts
    {
        private string? _title;
        private string? _footer;
        private readonly List<string> _blocks = [];

        public void SetTitle(string title)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(title);
            _title = title;
        }

        public void AddBlock(string renderedBlock) => _blocks.Add(renderedBlock);
        public void SetFooter(string footer) => _footer = footer;

        public static void EnsureValidTable(IReadOnlyList<string> headers, IReadOnlyList<IReadOnlyList<string>> rows)
        {
            if (headers.Count == 0)
                throw new ArgumentException("A table needs at least one column.", nameof(headers));

            foreach (var row in rows)
                if (row.Count != headers.Count)
                    throw new ArgumentException(
                        $"Row has {row.Count} cells but the table has {headers.Count} columns.", nameof(rows));
        }

        // Validates, hands out the parts and resets, so nothing leaks into the next report.
        public (string Title, IReadOnlyList<string> Blocks, string? Footer) Take()
        {
            if (_title is null)
                throw new InvalidOperationException("A report must have a title before Build().");

            var result = (_title, (IReadOnlyList<string>)_blocks.ToArray(), _footer);
            _title = null;
            _footer = null;
            _blocks.Clear();
            return result;
        }
    }
}
