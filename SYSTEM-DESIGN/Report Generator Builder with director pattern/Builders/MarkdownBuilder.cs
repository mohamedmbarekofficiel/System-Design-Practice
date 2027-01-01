using Report_Generator_Builder_with_director_pattern.Abstractions;
using Report_Generator_Builder_with_director_pattern.Domain;

namespace Report_Generator_Builder_with_director_pattern.Builders
{
    public sealed class MarkdownReportBuilder : IReportBuilder
    {
        private readonly ReportParts _parts = new();
        public string Format => "markdown";

        public void SetTitle(string title) => _parts.SetTitle(title);
        public void AddParagraph(string text) => _parts.AddBlock(text);
        public void AddFooter(string text) => _parts.SetFooter(text);

        public void AddTable(string caption, IReadOnlyList<string> headers, IReadOnlyList<IReadOnlyList<string>> rows)
        {
            ReportParts.EnsureValidTable(headers, rows);

            var lines = new List<string>
        {
            $"**{caption}**", "", Row(headers), Row(headers.Select(_ => "---"))
        };
            lines.AddRange(rows.Select(Row));

            _parts.AddBlock(string.Join("\n", lines));
        }

        public Report Build()
        {
            var (title, blocks, footer) = _parts.Take();

            var all = new List<string> { $"# {title}" };
            all.AddRange(blocks);
            if (footer is not null)
            {
                all.Add("---");
                all.Add($"_{footer}_");
            }

            return new Report(Format, title, string.Join("\n\n", all));
        }

        private static string Row(IEnumerable<string> cells) =>
            "| " + string.Join(" | ", cells.Select(c => c.Replace("|", "\\|"))) + " |";
    }
}
