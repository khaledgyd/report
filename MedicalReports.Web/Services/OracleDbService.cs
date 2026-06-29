using Oracle.ManagedDataAccess.Client;

namespace MedicalReports.Web.Services
{
    public class OracleDbService : IOracleDbService
    {
        private readonly IConfiguration _configuration;

        public OracleDbService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public OracleConnection CreateConnection()
        {
            var connection =
                new OracleConnection(
                    _configuration.GetConnectionString("OracleDb"));

          
            return connection;
        }
    }
}