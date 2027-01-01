using Report_Generator_Builder_with_director_pattern.Abstractions;
using Report_Generator_Builder_with_director_pattern.Domain;
using System.Net;
using System.Text;

namespace Report_Generator_Builder_with_director_pattern.Builders
{
    public sealed class HtmlReportBuilder : IReportBuilder
    {
        private readonly ReportParts _parts = new();
        public string Format => "html";

        public void SetTitle(string title) => _parts.SetTitle(title);
        public void AddParagraph(string text) => _parts.AddBlock($"<p>{Enc(text)}</p>");
        public void AddFooter(string text) => _parts.SetFooter(text);

        public void AddTable(string caption, IReadOnlyList<string> headers, IReadOnlyList<IReadOnlyList<string>> rows)
        {
            ReportParts.EnsureValidTable(headers, rows);

            var sb = new StringBuilder("<table>");
            sb.Append($"<caption>{Enc(caption)}</caption>");
            sb.Append("<tr>").AppendJoin("", headers.Select(h => $"<th>{Enc(h)}</th>")).Append("</tr>");
            foreach (var row in rows)
                sb.Append("<tr>").AppendJoin("", row.Select(c => $"<td>{Enc(c)}</td>")).Append("</tr>");
            sb.Append("</table>");

            _parts.AddBlock(sb.ToString());
        }

        public Report Build()
        {
            var (title, blocks, footer) = _parts.Take();

            var lines = new List<string> { $"<h1>{Enc(title)}</h1>" };
            lines.AddRange(blocks);
            if (footer is not null) lines.Add($"<footer>{Enc(footer)}</footer>");

            return new Report(Format, title, string.Join("\n", lines));
        }

        private static string Enc(string text) => WebUtility.HtmlEncode(text);
    }
}
