using Report_Generator_Builder_with_director_pattern.Domain;

namespace Report_Generator_Builder_with_director_pattern.Abstractions
{
    public interface IReportBuilder
    {

        public string Format { get; } 
        public void SetTitle(string title);
        public void AddParagraph(string content);
        public void AddTable(string caption, IReadOnlyList<string> headers, IReadOnlyList<IReadOnlyList<string>> rows);
        public void AddFooter(string content);
        public Report Build();  
    }
}
