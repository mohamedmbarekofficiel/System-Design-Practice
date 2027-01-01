using Microsoft.Extensions.DependencyInjection;
using Report_Generator_Builder_with_director_pattern.Abstractions;
using Report_Generator_Builder_with_director_pattern.Builders;
using Report_Generator_Builder_with_director_pattern.Core;
using Report_Generator_Builder_with_director_pattern.Recipes;

namespace Report_Generator_Builder_with_director_pattern.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddReportGenerator(this IServiceCollection services)
        {
            services.AddSingleton<TimeProvider>();

            services.AddTransient<IReportBuilder, HtmlReportBuilder>();
            services.AddTransient<IReportBuilder, MarkdownReportBuilder>();

            services.AddSingleton<IReportRecipe, DetailedRecipe>();
            services.AddSingleton<IReportRecipe, ExecutiveRecipe>();

            services.AddSingleton<ReportGenerator>();

            return services;
        }
    }
}
