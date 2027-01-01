using Report_Generator_Builder_with_director_pattern.Domain;


namespace Report_Generator_Builder_with_director_pattern.Abstractions
{
    public interface IReportRecipe
    {
        public void Construct(IReportBuilder builder, ReportData data);
    }
}
