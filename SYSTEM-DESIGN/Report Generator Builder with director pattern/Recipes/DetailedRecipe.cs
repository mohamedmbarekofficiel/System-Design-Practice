using Report_Generator_Builder_with_director_pattern.Abstractions;
using Report_Generator_Builder_with_director_pattern.Domain;
using System.Globalization;

namespace Report_Generator_Builder_with_director_pattern.Recipes
{
    public sealed class DetailedRecipe(TimeProvider clock) : IReportRecipe
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public void Construct(IReportBuilder builder, ReportData data)
        {
            builder.SetTitle($"{data.Title} - {data.Period}");
            builder.AddParagraph(ReportText.Summary(data));

            builder.AddTable("Sales by region", ["Region", "Revenue", "Orders"],
                data.Regions
                    .Select(r => (IReadOnlyList<string>)[r.Region, r.Revenue.ToString("N2", Inv), r.Orders.ToString(Inv)])
                    .ToList());

            builder.AddTable("Top products", ["Product", "Units sold", "Revenue"],
                data.TopProducts
                    .Select(p => (IReadOnlyList<string>)[p.Name, p.UnitsSold.ToString(Inv), p.Revenue.ToString("N2", Inv)])
                    .ToList());

            builder.AddFooter(ReportText.Footer(data, clock));
        }
    }
}
