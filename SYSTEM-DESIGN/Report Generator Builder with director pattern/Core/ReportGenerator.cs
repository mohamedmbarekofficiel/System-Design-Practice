using Report_Generator_Builder_with_director_pattern.Abstractions;
using Report_Generator_Builder_with_director_pattern.Domain;

namespace Report_Generator_Builder_with_director_pattern.Core
{
    public class ReportGenerator
    {
        public Report GenerateReport(ReportData data, IReportRecipe recipe, IReportBuilder builder)
        {
            ArgumentNullException.ThrowIfNull(builder);
            ArgumentNullException.ThrowIfNull(recipe);
            ArgumentNullException.ThrowIfNull(data);

            recipe.Construct(builder, data);
            return builder.Build();
        }
    }
}
