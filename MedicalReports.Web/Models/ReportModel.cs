namespace MedicalReports.Web.Models
{
    public class ReportModel
    {
        public string CitizenSSN { get; set; } = "";

        public string CitizenFullNameArabic { get; set; } = "";

        public long RequestId { get; set; }

        public long DecreeId { get; set; }

        public DateTime DecreeDate { get; set; }

        public string ProcedureCode { get; set; } = "";

        public string ProcedureArabicName { get; set; } = "";

        public decimal ProcedureCost { get; set; }

        public string DiagnosisArabicName { get; set; } = "";

        public string CommitteeArabicName { get; set; } = "";

        public string HospitalArabicName { get; set; } = "";
    }
}