using Dapper;
using MedicalReports.Web.Models;
using MedicalReports.Web.Services;

namespace MedicalReports.Web.Repository
{
    public class ReportRepository : IReportRepository
    {
        private readonly IOracleDbService _db;

        public ReportRepository(IOracleDbService db)
        {
            _db = db;
        }

        public async Task<IEnumerable<ReportModel>> SearchAsync(ReportFilter filter)
        {
            using var connection = _db.CreateConnection();

            await connection.OpenAsync();

            string sql = @"

SELECT

       CI.CITIZENSSN             CitizenSSN,

       CI.CITIZENFULLNAMEARABIC  CitizenFullNameArabic,

       RQ.REQUESTID              RequestId,

       DE.DECREEID               DecreeId,

       DE.DECREEDATE             DecreeDate,

       PRO.PROCEDURECODE         ProcedureCode,

       PRO.PROCEDUREARABICNAME   ProcedureArabicName,

       RP.COST                   ProcedureCost,

       DIAG.DIAGNOSISARABICNAME  DiagnosisArabicName,

       COMM.COMMITTEEARABICNAME  CommitteeArabicName,

       HP.HOSPITALARABICNAME     HospitalArabicName

FROM DECREES DE

INNER JOIN REQUESTS RQ
ON RQ.REQUESTID=DE.REQUESTID

INNER JOIN RECOMMENDATION RECM
ON RECM.RECOMMENDATIONID=DE.RECOMMENDATIONID

INNER JOIN RECOMMMEDPROC RP
ON RP.RECOMMENDATIONID=RECM.RECOMMENDATIONID

INNER JOIN HOSPITALSERVICES HS
ON HS.HOSPITALSERVICEID=RP.HOSPITALSERVICEID

INNER JOIN PROCEDURES PRO
ON PRO.PROCEDURECODE=HS.MEDICAPROCEDURECODE

INNER JOIN CITIZEN CI
ON CI.CITIZENSSN=RQ.CITIZENSSN

INNER JOIN DIAGNOSIS DIAG
ON DIAG.ICD10CODE=RQ.FINALICD10CODE

INNER JOIN COMMITTEE COMM
ON COMM.COMMITTEEID=DIAG.COMMLISTCODE

LEFT JOIN HOSPITALS HP
ON HP.HOSPITALID=RQ.RECOMMHOSPITALID

WHERE DE.LASTSTATUSID=1

AND RQ.LASTSTATUSID=11

AND DE.DECREEDATE BETWEEN
NVL(:FromDate,DATE'2000-01-01')
AND NVL(:ToDate,DATE'2099-12-31')

AND
(
:Hospital IS NULL
OR UPPER(HP.HOSPITALARABICNAME)
LIKE '%'||UPPER(:Hospital)||'%'
)

AND
(
:Diagnosis IS NULL
OR UPPER(DIAG.DIAGNOSISARABICNAME)
LIKE '%'||UPPER(:Diagnosis)||'%'
)

AND
(
:Procedure IS NULL
OR UPPER(PRO.PROCEDUREARABICNAME)
LIKE '%'||UPPER(:Procedure)||'%'
)

ORDER BY DE.DECREEID DESC";

            return await connection.QueryAsync<ReportModel>(
                sql,
                new
                {
                    filter.FromDate,
                    filter.ToDate,
                    filter.Hospital,
                    filter.Diagnosis,
                    filter.Procedure
                });
        }
    }
}