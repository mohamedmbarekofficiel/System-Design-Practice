// Task: split IReportStore into role-specific contracts without changing behavior (Interface Segregation).
// - One read-only contract with Read() and one write-only contract with Write(text).
// - MemoryReportStore implements both.
// - PreviewPane depends only on the reader; ReportImporter depends only on the writer.
// - ReportWorkspace keeps its public API and wires one store into both clients.


public interface IReportReader
{
    string Read();
}

public interface IReportWriter
{
    void Write(string text);
}

public class MemoryReportStore : IReportReader, IReportWriter
{
    private string text = "";

    public string Read()
    {
        return text;
    }

    public void Write(string text)
    {
        this.text = text;
    }
}

public class ReportImporter
{
    private readonly IReportWriter writer;
    private int imports;

    public ReportImporter(IReportWriter writer)
    {
        this.writer = writer;
    }

    public bool ImportText(string text)
    {
        writer.Write(text);
        imports++;
        return true;
    }

    public int Count()
    {
        return imports;
    }
}

public class PreviewPane
{
    private readonly IReportReader reader;
    private int previews;

    public PreviewPane(IReportReader reader)
    {
        this.reader = reader;
    }

    public string Preview()
    {
        previews++;
        return "PREVIEW: " + reader.Read();
    }

    public int Count()
    {
        return previews;
    }
}

public class ReportWorkspace
{
    private readonly ReportImporter importer;
    private readonly PreviewPane previewPane;

    public ReportWorkspace()
    {
        MemoryReportStore store = new MemoryReportStore();
        importer = new ReportImporter(store);
        previewPane = new PreviewPane(store);
    }

    public bool ImportText(string text)
    {
        return importer.ImportText(text);
    }

    public string Preview()
    {
        return previewPane.Preview();
    }

    public int ImportCount()
    {
        return importer.Count();
    }

    public int PreviewCount()
    {
        return previewPane.Count();
    }
}