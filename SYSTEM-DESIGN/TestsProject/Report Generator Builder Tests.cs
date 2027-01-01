using Report_Generator_Builder_with_director_pattern.Abstractions;
using Report_Generator_Builder_with_director_pattern.Builders;
using Report_Generator_Builder_with_director_pattern.Domain;
using Report_Generator_Builder_with_director_pattern.Recipes;
using Report_Generator_Builder_with_director_pattern.Core;

[TestClass]
public class ReportBuilderContractTests
{
    // The SAME assertions run on EVERY builder: this is the LSP evidence.
    private static IReportBuilder[] AllBuilders() => [new HtmlReportBuilder(), new MarkdownReportBuilder()];

    [TestMethod]
    public void Build_without_title_throws()
    {
        foreach (var builder in AllBuilders())
            Assert.ThrowsExactly<InvalidOperationException>(() => builder.Build());
    }

    [TestMethod]
    public void Builder_is_reusable_and_leaks_nothing_into_the_next_report()
    {
        foreach (var builder in AllBuilders())
        {
            builder.SetTitle("One");
            builder.AddParagraph("first-only");
            builder.AddFooter("old footer");
            builder.Build();

            builder.SetTitle("Two");
            var second = builder.Build();

            Assert.IsTrue(second.Content.Contains("Two"));
            Assert.IsFalse(second.Content.Contains("first-only"));
            Assert.IsFalse(second.Content.Contains("old footer"));
        }
    }

    [TestMethod]
    public void Second_build_without_new_title_throws()
    {
        foreach (var builder in AllBuilders())
        {
            builder.SetTitle("One");
            builder.Build();
            Assert.ThrowsExactly<InvalidOperationException>(() => builder.Build());
        }
    }

    [TestMethod]
    public void Table_row_with_wrong_length_is_rejected_immediately()
    {
        foreach (var builder in AllBuilders())
            Assert.ThrowsExactly<ArgumentException>(() =>
                builder.AddTable("T", ["A", "B"], [["only-one"]]));
    }
}

[TestClass]
public class HtmlReportBuilderTests
{
    [TestMethod]
    public void Escapes_special_characters_in_title_and_text()
    {
        var builder = new HtmlReportBuilder();
        builder.SetTitle("A & B <Q1>");
        builder.AddParagraph("x < y");

        var report = builder.Build();

        Assert.AreEqual("html", report.Format);
        Assert.AreEqual("A & B <Q1>", report.Title);                      // raw title is preserved
        Assert.AreEqual("<h1>A &amp; B &lt;Q1&gt;</h1>\n<p>x &lt; y</p>", report.Content);
    }

    [TestMethod]
    public void Title_is_first_and_footer_is_last_whatever_the_call_order()
    {
        var builder = new HtmlReportBuilder();
        builder.AddFooter("f");
        builder.AddParagraph("p");
        builder.SetTitle("T");

        Assert.AreEqual("<h1>T</h1>\n<p>p</p>\n<footer>f</footer>", builder.Build().Content);
    }
}

[TestClass]
public class MarkdownReportBuilderTests
{
    [TestMethod]
    public void Escapes_pipes_inside_table_cells()
    {
        var builder = new MarkdownReportBuilder();
        builder.SetTitle("T");
        builder.AddTable("Sales", ["Region", "Orders"], [["North|East", "3"]]);

        var expected = "# T\n\n**Sales**\n\n| Region | Orders |\n| --- | --- |\n| North\\|East | 3 |";
        Assert.AreEqual(expected, builder.Build().Content);
    }

    [TestMethod]
    public void Title_is_first_and_footer_is_last_whatever_the_call_order()
    {
        var builder = new MarkdownReportBuilder();
        builder.AddFooter("f");
        builder.AddParagraph("p");
        builder.SetTitle("T");

        Assert.AreEqual("# T\n\np\n\n---\n\n_f_", builder.Build().Content);
    }
}

[TestClass]
public class RecipeAndGeneratorTests
{
    private static readonly TimeProvider Clock =
        new FixedTimeProvider(new DateTimeOffset(2026, 3, 31, 0, 0, 0, TimeSpan.Zero));

    private static ReportData Data() => new(
        "Sales", "2026-Q1", "Mohamed", 1500.5m,
        [new RegionSales("North", 900m, 3), new RegionSales("South", 600.5m, 7)],
        [new ProductSales("Widget", 40, 800m)]);

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    // Records steps and knows NOTHING about any format: proves recipes are format-free.
    private sealed class RecordingBuilder : IReportBuilder
    {
        public List<string> Steps { get; } = [];
        public string Format => "recording";
        public void SetTitle(string title) => Steps.Add($"title:{title}");
        public void AddParagraph(string text) => Steps.Add($"p:{text}");
        public void AddTable(string caption, IReadOnlyList<string> headers, IReadOnlyList<IReadOnlyList<string>> rows) =>
            Steps.Add($"table:{caption}:{rows.Count}");
        public void AddFooter(string text) => Steps.Add($"footer:{text}");
        public Report Build() => new(Format, "t", string.Join("|", Steps));
    }

    [TestMethod]
    public void Executive_recipe_calls_title_summary_footer()
    {
        var recorder = new RecordingBuilder();

        new ExecutiveRecipe(Clock).Construct(recorder, Data());

        CollectionAssert.AreEqual(new[]
        {
            "title:Sales - 2026-Q1",
            "p:Total revenue: 1,500.50 across 10 orders.",
            "footer:Generated by Mohamed on 2026-03-31"
        }, recorder.Steps);
    }

    [TestMethod]
    public void Detailed_recipe_adds_the_two_tables_before_the_footer()
    {
        var recorder = new RecordingBuilder();

        new DetailedRecipe(Clock).Construct(recorder, Data());

        CollectionAssert.AreEqual(new[]
        {
            "title:Sales - 2026-Q1",
            "p:Total revenue: 1,500.50 across 10 orders.",
            "table:Sales by region:2",
            "table:Top products:1",
            "footer:Generated by Mohamed on 2026-03-31"
        }, recorder.Steps);
    }

    [TestMethod]
    public void Same_recipe_works_with_every_format()
    {
        var generator = new ReportGenerator();

        foreach (IReportBuilder builder in new IReportBuilder[] { new HtmlReportBuilder(), new MarkdownReportBuilder() })
        {
            var report = generator.GenerateReport(Data(), new ExecutiveRecipe(Clock), builder);
            Assert.AreEqual("Sales - 2026-Q1", report.Title);
        }
    }

    [TestMethod]
    public void Detailed_markdown_report_end_to_end()
    {
        var report = new ReportGenerator().GenerateReport(Data(), new DetailedRecipe(Clock), new MarkdownReportBuilder());

        Assert.AreEqual("markdown", report.Format);
        Assert.IsTrue(report.Content.StartsWith("# Sales - 2026-Q1"));
        Assert.IsTrue(report.Content.Contains("| Region | Revenue | Orders |"));
        Assert.IsTrue(report.Content.Contains("| North | 900.00 | 3 |"));
        Assert.IsTrue(report.Content.EndsWith("_Generated by Mohamed on 2026-03-31_"));
    }
}