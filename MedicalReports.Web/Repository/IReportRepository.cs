using MedicalReports.Web.Models;

namespace MedicalReports.Web.Repository
{
    public interface IReportRepository
    {
        Task<IEnumerable<ReportModel>> SearchAsync(ReportFilter filter);
    }
}