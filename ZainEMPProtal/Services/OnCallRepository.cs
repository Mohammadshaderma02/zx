using Dapper;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using ZainEMPProtal.Models.OnCall;

namespace ZainEMPProtal.Services
{
    public interface IOnCallRepository
    {
        Task<OnCallNumberResponse?> GetCurrentOnCallNumberAsync(string msisdn);
        Task<bool> UpdateOnCallNumberAsync(string msisdn, string newOnCallNumber, string updatedBy);
        Task<List<OnCallHistory>> GetOnCallHistoryAsync(string msisdn, int limit = 10);
        Task<List<OnCallTeamMember>> GetAllOnCallTeamMembersAsync();
    }

    public class OnCallRepository : IOnCallRepository
    {
        private readonly string _oracleConnectionString;
        private readonly ILogger<OnCallRepository> _logger;

        public OnCallRepository(IConfiguration configuration, ILogger<OnCallRepository> logger)
        {
            _oracleConnectionString = configuration.GetConnectionString("OracleConnection")
                ?? throw new ArgumentNullException("OracleConnection string not found");
            _logger = logger;
        }

        /// <summary>
        /// Get current on-call number for a MSISDN
        /// </summary>
        public async Task<OnCallNumberResponse?> GetCurrentOnCallNumberAsync(string msisdn)
        {
            try
            {
                using var connection = new OracleConnection(_oracleConnectionString);
                await connection.OpenAsync();

                var sql = @"
                    SELECT 
                        MSISDN,
                        SERVICE_SYNTAX,
                        REQUEST_DATE,
                        ORDER_TYPE
                    FROM SYN_SERVICE_ORDER_MASTER_EMA
                    WHERE ORDER_TYPE = '309' 
                      AND MSISDN = :MSISDN and rownum=1
                    ORDER BY REQUEST_DATE DESC 
                   ";

                var parameters = new OracleDynamicParameters();
                parameters.Add("MSISDN", msisdn, OracleDbType.Varchar2, ParameterDirection.Input);

                var result = await connection.QueryFirstOrDefaultAsync<dynamic>(sql, parameters);

                if (result == null)
                {
                    _logger.LogWarning("No on-call number found for MSISDN: {MSISDN}", msisdn);
                    return null;
                }

                // Extract on-call number from SERVICE_SYNTAX (5th element, index 4)
                string serviceSyntax = result.SERVICE_SYNTAX?.ToString() ?? "";
                string onCallNumber = ExtractOnCallNumber(serviceSyntax);

                return new OnCallNumberResponse
                {
                    MSISDN = result.MSISDN?.ToString() ?? "",
                    OnCallNumber = onCallNumber,
                    LastUpdated = result.REQUEST_DATE,
                    Status = "Active"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting current on-call number for MSISDN: {MSISDN}", msisdn);
                throw;
            }
        }

        /// <summary>
        /// Update on-call number by calling Oracle stored procedure
        /// </summary>
        /// 
        public async Task<bool> UpdateOnCallNumberAsync(string msisdn, string newOnCallNumber, string updatedBy)
        {
            try
            {
                using var connection = new OracleConnection(_oracleConnectionString);
                await connection.OpenAsync();

                // Get next sequence value
                const string seqSql = "SELECT sq_som_seq.NEXTVAL FROM DUAL";
                var sequenceId = await connection.QueryFirstOrDefaultAsync<int>(seqSql);
                var orderId = $"SDP{sequenceId}";

                // Format MSISDN (convert to 962 format if needed)
                //string formattedMSISDN = FormatMSISDN(msisdn);
                string formattedNewNumber = FormatMSISDN(newOnCallNumber);

                // Build service order string
                string serviceOrder = $"msisdn {msisdn};c_number_1 {formattedNewNumber};";

                // Use DynamicParameters and add OracleParameter manually to the command
                var parameters = new DynamicParameters();

                // Input parameters
                parameters.Add("ID", orderId, DbType.String, ParameterDirection.Input);
                parameters.Add("SERVICE_ORDER", serviceOrder, DbType.String, ParameterDirection.Input);
                parameters.Add("ORDER_TYPE", 309, DbType.Int32, ParameterDirection.Input);
                parameters.Add("REQ_DATE", DateTime.Now, DbType.DateTime, ParameterDirection.Input);
                parameters.Add("User_ID", updatedBy, DbType.String, ParameterDirection.Input);
                parameters.Add("SRC", "PPD", DbType.String, ParameterDirection.Input);

                // Output parameters
                parameters.Add("ERORR", dbType: DbType.Int32, direction: ParameterDirection.Output);
                parameters.Add("ERRORDESCRIPTION", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

                await connection.ExecuteAsync(
                    "backes.send_service_order_sp_ema_new",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                // Get output
                var errorCode = parameters.Get<int>("ERORR");
                var errorDescription = parameters.Get<string>("ERRORDESCRIPTION");

                if (errorCode != 0)
                {
                    _logger.LogError(
                        "Oracle procedure send_service_order_sp_ema_new returned error code {ErrorCode} for MSISDN {MSISDN}. Description: {ErrorDescription}. ServiceOrder: {ServiceOrder}",
                        errorCode, msisdn, errorDescription, serviceOrder);
                    return false;
                }

                _logger.LogInformation(
                    "Successfully updated on-call number for MSISDN {MSISDN} to {NewNumber}. OrderId: {OrderId}",
                    msisdn, newOnCallNumber, orderId);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating on-call number for MSISDN {MSISDN}", msisdn);
                throw;
            }
        }
        //public async Task<bool> UpdateOnCallNumberAsync(string msisdn, string newOnCallNumber, string updatedBy)
        //{
        //    try
        //    {
        //        using var connection = new OracleConnection(_oracleConnectionString);
        //        await connection.OpenAsync();

        //        // Get next sequence value
        //        var seqSql = "SELECT sq_som_seq.NEXTVAL FROM DUAL";
        //        var sequenceId = await connection.QueryFirstOrDefaultAsync<int>(seqSql);
        //        var orderId = $"SDP{sequenceId}";

        //        // Format MSISDN (convert to 962 format if needed)
        //        string formattedMSISDN = FormatMSISDN(msisdn);
        //        string formattedNewNumber = FormatMSISDN(newOnCallNumber);

        //        // Build service order string
        //        string serviceOrder = $"msisdn 0790105027;c_number_1 {formattedNewNumber};";

        //        // Call stored procedure
        //        var parameters = new OracleDynamicParameters();
        //        parameters.Add("ID", orderId, OracleDbType.Varchar2, ParameterDirection.Input);
        //        parameters.Add("SERVICE_ORDER", serviceOrder, OracleDbType.Varchar2, ParameterDirection.Input);
        //        parameters.Add("ORDER_TYPE", 309, OracleDbType.Int32, ParameterDirection.Input);
        //        parameters.Add("User_ID", updatedBy, OracleDbType.Varchar2, ParameterDirection.Input);
        //        parameters.Add("REQ_DATE", DateTime.Now, OracleDbType.Date, ParameterDirection.Input);
        //        parameters.Add("SRC", "PPD", OracleDbType.Varchar2, ParameterDirection.Input);
        //        parameters.Add("ERORR", dbType: OracleDbType.Int32, direction: ParameterDirection.Output);

        //        await connection.ExecuteAsync(
        //            "send_service_order_sp_ema_new",
        //            parameters,
        //            commandType: CommandType.StoredProcedure);

        //        // Check error code
        //        var errorCode = parameters.Get<int>("p_ERROR");

        //        if (errorCode != 0)
        //        {
        //            _logger.LogError("Oracle procedure returned error code: {ErrorCode} for MSISDN: {MSISDN}",
        //                errorCode, msisdn);
        //            return false;
        //        }

        //        _logger.LogInformation("Successfully updated on-call number for MSISDN: {MSISDN} to {NewNumber}",
        //            msisdn, newOnCallNumber);

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error updating on-call number for MSISDN: {MSISDN}", msisdn);
        //        throw;
        //    }
        //}

        /// <summary>
        /// Get history of on-call number changes
        /// </summary>
        public async Task<List<OnCallHistory>> GetOnCallHistoryAsync(string msisdn, int limit = 10)
        {
            try
            {
                using var connection = new OracleConnection(_oracleConnectionString);
                await connection.OpenAsync();

                var sql = @"
                    SELECT 
                        ID,
                        MSISDN,
                        SERVICE_SYNTAX,
                        REQUEST_DATE,
                        ORDER_TYPE,
                        USER_ID,
                        STATUS
                    FROM SYN_SERVICE_ORDER_MASTER_EMA 
                    WHERE ORDER_TYPE = '309' 
                      AND MSISDN = :MSISDN
                    ORDER BY REQUEST_DATE DESC 
                    FETCH FIRST :LIMIT ROWS ONLY";

                var parameters = new OracleDynamicParameters();
                parameters.Add("MSISDN", msisdn, OracleDbType.Varchar2, ParameterDirection.Input);
                parameters.Add("LIMIT", limit, OracleDbType.Int32, ParameterDirection.Input);

                var results = await connection.QueryAsync<dynamic>(sql, parameters);

                var history = new List<OnCallHistory>();
                string previousNumber = "";

                foreach (var row in results)
                {
                    string serviceSyntax = row.SERVICE_SYNTAX?.ToString() ?? "";
                    string currentNumber = ExtractOnCallNumber(serviceSyntax);

                    history.Add(new OnCallHistory
                    {
                        ID = row.ID?.ToString() ?? "",
                        MSISDN = row.MSISDN?.ToString() ?? "",
                        NewOnCallNumber = currentNumber,
                        OldOnCallNumber = previousNumber,
                        ChangeDate = row.REQUEST_DATE,
                        ChangedBy = row.USER_ID?.ToString() ?? "",
                        OrderType = row.ORDER_TYPE?.ToString() ?? "",
                        Status = row.STATUS?.ToString() ?? ""
                    });

                    previousNumber = currentNumber;
                }

                return history;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting on-call history for MSISDN: {MSISDN}", msisdn);
                throw;
            }
        }

        /// <summary>
        /// Get all on-call team members
        /// </summary>
        public async Task<List<OnCallTeamMember>> GetAllOnCallTeamMembersAsync()
        {
            try
            {
                using var connection = new OracleConnection(_oracleConnectionString);
                await connection.OpenAsync();

                var sql = @"
                    SELECT DISTINCT
                        MSISDN,
                        SERVICE_SYNTAX,
                        REQUEST_DATE,
                        ORDER_TYPE,
                        STATUS
                    FROM (
                        SELECT 
                            MSISDN,
                            SERVICE_SYNTAX,
                            REQUEST_DATE,
                            ORDER_TYPE,
                            STATUS,
                            ROW_NUMBER() OVER (PARTITION BY MSISDN ORDER BY REQUEST_DATE DESC) as rn
                        FROM SYN_SERVICE_ORDER_MASTER_EMA 
                        WHERE ORDER_TYPE = '309'
                    ) WHERE rn = 1
                    ORDER BY REQUEST_DATE DESC";

                var results = await connection.QueryAsync<dynamic>(sql);

                var teamMembers = new List<OnCallTeamMember>();

                foreach (var row in results)
                {
                    string serviceSyntax = row.SERVICE_SYNTAX?.ToString() ?? "";
                    string onCallNumber = ExtractOnCallNumber(serviceSyntax);

                    teamMembers.Add(new OnCallTeamMember
                    {
                        MSISDN = row.MSISDN?.ToString() ?? "",
                        CurrentOnCallNumber = onCallNumber,
                        RequestDate = row.REQUEST_DATE,
                        OrderType = row.ORDER_TYPE?.ToString() ?? "",
                        ServiceSyntax = serviceSyntax,
                        Status = row.STATUS?.ToString() ?? ""
                    });
                }

                return teamMembers;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all on-call team members");
                throw;
            }
        }

        /// <summary>
        /// Extract on-call number from SERVICE_SYNTAX string
        /// SERVICE_SYNTAX format: "field1,field2,field3,field4,onCallNumber,..."
        /// </summary>
        private string ExtractOnCallNumber(string serviceSyntax)
        {
            if (string.IsNullOrEmpty(serviceSyntax))
                return "";

            var parts = serviceSyntax.Split(',');
            return parts.Length > 4 ? parts[4].Trim() : "";
        }

        /// <summary>
        /// Format MSISDN to 962 format if needed
        /// </summary>
        private string FormatMSISDN(string msisdn)
        {
            if (string.IsNullOrEmpty(msisdn))
                return msisdn;

            // Remove any spaces or special characters
            msisdn = msisdn.Trim().Replace(" ", "").Replace("-", "");

            // Convert to 962 format if starts with 079, 070, 019, or 0419
            if (msisdn.StartsWith("079") || msisdn.StartsWith("070") ||
                msisdn.StartsWith("019") || msisdn.StartsWith("0419"))
            {
                return "962" + msisdn.Substring(1);
            }

            return msisdn;
        }
    }

    /// <summary>
    /// Helper class for Oracle dynamic parameters
    /// </summary>
    public class OracleDynamicParameters : SqlMapper.IDynamicParameters
    {
        private readonly DynamicParameters _dynamicParameters = new DynamicParameters();
        private readonly List<OracleParameter> _oracleParameters = new List<OracleParameter>();

        public void Add(string name, object? value = null, OracleDbType? dbType = null, ParameterDirection? direction = null)
        {
            var oracleParameter = new OracleParameter(name, value ?? DBNull.Value);

            if (dbType.HasValue)
                oracleParameter.OracleDbType = dbType.Value;

            if (direction.HasValue)
                oracleParameter.Direction = direction.Value;

            _oracleParameters.Add(oracleParameter);
        }

        public void AddDynamicParams(object param)
        {
            _dynamicParameters.AddDynamicParams(param);
        }

        public void AddParameters(IDbCommand command, SqlMapper.Identity identity)
        {
            ((SqlMapper.IDynamicParameters)_dynamicParameters).AddParameters(command, identity);

            var oracleCommand = command as OracleCommand;
            if (oracleCommand != null)
            {
                oracleCommand.Parameters.AddRange(_oracleParameters.ToArray());
            }
        }

        public T Get<T>(string name)
        {
            var parameter = _oracleParameters.FirstOrDefault(p => p.ParameterName == name);
            if (parameter != null)
            {
                return (T)parameter.Value;
            }
            return default(T);
        }
    }
}
