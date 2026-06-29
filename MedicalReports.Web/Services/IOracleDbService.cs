using Oracle.ManagedDataAccess.Client;

namespace MedicalReports.Web.Services
{
    public interface IOracleDbService
    {
        OracleConnection CreateConnection();
    }
}