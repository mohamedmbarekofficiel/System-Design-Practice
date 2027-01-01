namespace Report_Generator_Builder_with_director_pattern.Domain
{
    public sealed record RegionSales(string Region, decimal Revenue, int Orders);
    public sealed record ProductSales(string Name, int UnitsSold, decimal Revenue);
    public sealed record ReportData(string Title, string Period, string Author, decimal TotalRevenue,
        IReadOnlyList<RegionSales> Regions, IReadOnlyList<ProductSales> TopProducts);
    public sealed record Report(string Format, string Title, string Content);
}
