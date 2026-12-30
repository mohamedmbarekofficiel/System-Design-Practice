public class ReportSection {
    public string Heading { get; private set; }
    public string Content { get; private set; }

    public ReportSection(string heading, string content) {
        Heading = heading;
        Content = content;
    }
}

public class ReportDoc {
    private readonly string title;
    private readonly string subtitle;
    private readonly string footer;
    private readonly List<ReportSection> sections;
    private readonly List<string> charts;

    public ReportDoc(ReportBuilder builder) {
        title = builder.Title;
        subtitle = builder.Subtitle;
        footer = builder.Footer;
        sections = new List<ReportSection>(builder.Sections);
        charts = new List<string>(builder.Charts);
    }

    public string Render() {
        List<string> numbered = new List<string>();
        for (int i = 0; i < sections.Count; i++) {
            numbered.Add((i + 1) + ". " + sections[i].Heading + ": " + sections[i].Content);
        }
        return "Report{title='" + title
             + "', subtitle='" + subtitle
             + "', sections=[" + string.Join(" | ", numbered)
             + "], charts=[" + string.Join(", ", charts)
             + "], footer='" + footer + "'}";
    }
}

// Implement the complete ReportBuilder class here.
public class ReportBuilder
{
    public string Title;
    public string Subtitle = string.Empty;
    public string Footer = string.Empty;
    public List<ReportSection> Sections = new List<ReportSection>();
    public List<string> Charts = new List<string>();

    public ReportDoc Build()
    {
        if (CanBuild())
        {
            return new ReportDoc(this);
        }

        return null;
    }

    public ReportBuilder(string title)
    {
        Title = title;
    }

    public ReportBuilder SetSubtitle(string text)
    {
        Subtitle = text;
        return this;
    }

    public ReportBuilder SetFooter(string text)
    {
        Footer = text;
        return this;
    }

    public ReportBuilder AddSection(string heading, string content)
    {
        Sections.Add(new ReportSection(heading, content));
        return this;
    }

    public ReportBuilder AddChart(string chart)
    {
        Charts.Add(chart);
        return this;
    }

    public int SectionCount()
    {
        return Sections.Count;
    }

    public bool CanBuild()
    {
        return SectionCount() > 0;
    }
}
public class ReportComposer {
    private ReportBuilder draft = null;
    private readonly List<ReportDoc> built = new List<ReportDoc>();

    public ReportComposer() {
    }

    public bool Start(string title) {
        if (title.Length == 0) {
            return false;
        }
        draft = new ReportBuilder(title);
        return true;
    }

    public bool Subtitle(string text) {
        if (draft == null) {
            return false;
        }
        draft.SetSubtitle(text);
        return true;
    }

    public bool AddSection(string heading, string content) {
        if (draft == null) {
            return false;
        }
        draft.AddSection(heading, content);
        return true;
    }

    public bool AddChart(string name) {
        if (draft == null) {
            return false;
        }
        draft.AddChart(name);
        return true;
    }

    public bool Footer(string text) {
        if (draft == null) {
            return false;
        }
        draft.SetFooter(text);
        return true;
    }

    public bool Discard() {
        if (draft == null) {
            return false;
        }
        draft = null;
        return true;
    }

    public string Build() {
        if (draft == null) {
            return "Error: no report started";
        }
        ReportDoc report = draft.Build();
        if (report == null) {
            return "Error: Report must have at least one section";
        }
        built.Add(report);
        return report.Render();
    }

    public string Rendered(int index) {
        if (index < 0 || index >= built.Count) {
            return "ERROR: no such report";
        }
        return built[index].Render();
    }

    public int SectionCount() {
        if (draft == null) {
            return 0;
        }
        return draft.SectionCount();
    }

    public int BuildCount() {
        return built.Count;
    }
}