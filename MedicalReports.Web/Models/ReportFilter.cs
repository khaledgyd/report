namespace MedicalReports.Web.Models
{
    public class ReportFilter
    {
        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        public string? Hospital { get; set; }

        public string? Diagnosis { get; set; }

        public string? Procedure { get; set; }
    }
}