using Report_Generator_Builder_with_director_pattern.Abstractions;
using Report_Generator_Builder_with_director_pattern.Domain;

namespace Report_Generator_Builder_with_director_pattern.Recipes
{
    public sealed class ExecutiveRecipe(TimeProvider clock) : IReportRecipe
    {
        public void Construct(IReportBuilder builder, ReportData data)
        {
            builder.SetTitle($"{data.Title} - {data.Period}");
            builder.AddParagraph(ReportText.Summary(data));
            builder.AddFooter(ReportText.Footer(data, clock));
        }
    }
}
