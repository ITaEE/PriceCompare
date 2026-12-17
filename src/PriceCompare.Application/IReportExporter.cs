using PriceCompare.Core;

namespace PriceCompare.Application;

public enum ReportLanguage { English, Russian }

public interface IReportExporter
{
    Task ExportAsync(
        string destinationPath,
        ComparisonResult result,
        CancellationToken cancellationToken = default,
        ReportLanguage language = ReportLanguage.English);
}
