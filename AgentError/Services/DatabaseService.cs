using AgentError.Models;
using Microsoft.Data.SqlClient;

namespace AgentError.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString =
            "Data Source=WPEC5009SDSQL01;Persist Security Info=True;User ID=SA-CHIPCSSRp.WPSQL01;Password=KYM@fDm6BxAUWnWC;Pooling=False;MultipleActiveResultSets=False;Encrypt=False;TrustServerCertificate=True;Application Name=\"SQL Server Management Studio\";Command Timeout=0";

        // ??? Authentication ???????????????????????????????????????????????????????

        public Employee? AuthenticateUser(string email, string password)
        {
            // NOTE: In production, passwords should be hashed.
            // This assumes a PasswordHash column exists, or adapt as needed.
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(
                "SELECT Id, SupervisorId, FirstName, LastName, Email, Position, Role, Department, IsActive " +
                "FROM dimEmployee WHERE Email = @Email AND IsActive = 1", conn);
            cmd.Parameters.AddWithValue("@Email", email);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return MapEmployee(reader);
            }
            return null;
        }

        // ??? Employees ????????????????????????????????????????????????????????????

        public List<Employee> GetAgentsBysupervisor(int supervisorId)
        {
            var list = new List<Employee>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(
                "SELECT Id, SupervisorId, FirstName, LastName, Email, Position, Role, Department, IsActive " +
                "FROM dimEmployee WHERE SupervisorId = @SupId AND Position = 'Agent' AND IsActive = 1", conn);
            cmd.Parameters.AddWithValue("@SupId", supervisorId);
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) list.Add(MapEmployee(reader));
            return list;
        }

        public List<Employee> GetAllAgents()
        {
            var list = new List<Employee>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(
                "SELECT Id, SupervisorId, FirstName, LastName, Email, Position, Role, Department, IsActive " +
                "FROM dimEmployee WHERE Position = 'Agent' AND IsActive = 1", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) list.Add(MapEmployee(reader));
            return list;
        }

        public List<Employee> GetAllSupervisors()
        {
            var list = new List<Employee>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(
                "SELECT Id, SupervisorId, FirstName, LastName, Email, Position, Role, Department, IsActive " +
                "FROM dimEmployee WHERE Position = 'Supervisor' AND IsActive = 1", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) list.Add(MapEmployee(reader));
            return list;
        }

        // ??? Error Categories ?????????????????????????????????????????????????????

        public List<ErrorCategory> GetErrorCategories()
        {
            var list = new List<ErrorCategory>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand(
                "SELECT Id, ErrorCategory, ErrorSeverity, IsActive FROM dimErrorCategory WHERE IsActive = 1", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ErrorCategory
                {
                    Id = reader.GetInt32(0),
                    ErrorCategoryName = reader.IsDBNull(1) ? "" : reader.GetString(1),
                    ErrorSeverity = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    IsActive = reader.IsDBNull(3) ? null : (bool?)reader.GetBoolean(3)
                });
            }
            return list;
        }

        // ??? Agent Errors ?????????????????????????????????????????????????????????

        public List<AgentErrorRecord> GetErrorsBySupervisor(int supervisorId)
        {
            return GetErrors("WHERE ae.fkSupervisor = @Filter", supervisorId);
        }

        public List<AgentErrorRecord> GetErrorsByAgent(int agentId)
        {
            return GetErrors("WHERE ae.fkAgent = @Filter", agentId);
        }

        public List<AgentErrorRecord> GetAllErrors()
        {
            return GetErrors(null, null);
        }

        private List<AgentErrorRecord> GetErrors(string? whereClause, int? paramValue)
        {
            var list = new List<AgentErrorRecord>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var sql = @"
                SELECT ae.Id, ae.fkAgent, ae.fkSupervisor, ae.fkCreatedBy, ae.fkModifiedBy,
                       ae.fkdimErrorCategory, ae.DateReviewed, ae.DateTouchedByRep,
                       ae.AccountNumber, ae.OrderNumber, ae.OrderType, ae.Supply,
                       ae.IsContinueCare, ae.IsPossibleLoopback, ae.IsRepCoached,
                       ae.TotalAmount, ae.CorrectionAction, ae.Notes, ae.CreatedAt, ae.ModifiedAt,
                       a.FirstName + ' ' + a.LastName AS AgentName,
                       s.FirstName + ' ' + s.LastName AS SupervisorName,
                       ec.ErrorCategory AS ErrorCategoryName,
                       ec.ErrorSeverity
                FROM ftAgentError ae
                LEFT JOIN dimEmployee a ON ae.fkAgent = a.Id
                LEFT JOIN dimEmployee s ON ae.fkSupervisor = s.Id
                LEFT JOIN dimErrorCategory ec ON ae.fkdimErrorCategory = ec.Id
                " + (whereClause ?? "") + @"
                ORDER BY ae.CreatedAt DESC";
            using var cmd = new SqlCommand(sql, conn);
            if (paramValue.HasValue)
                cmd.Parameters.AddWithValue("@Filter", paramValue.Value);
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) list.Add(MapAgentError(reader));
            return list;
        }

        public void InsertAgentError(AgentErrorRecord record)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var sql = @"
                INSERT INTO ftAgentError
                    (fkAgent, fkSupervisor, fkCreatedBy, fkModifiedBy, fkdimErrorCategory,
                     DateReviewed, DateTouchedByRep, AccountNumber, OrderNumber, OrderType,
                     Supply, IsContinueCare, IsPossibleLoopback, IsRepCoached,
                     TotalAmount, CorrectionAction, Notes, CreatedAt, ModifiedAt)
                VALUES
                    (@fkAgent, @fkSupervisor, @fkCreatedBy, @fkModifiedBy, @fkdimErrorCategory,
                     @DateReviewed, @DateTouchedByRep, @AccountNumber, @OrderNumber, @OrderType,
                     @Supply, @IsContinueCare, @IsPossibleLoopback, @IsRepCoached,
                     @TotalAmount, @CorrectionAction, @Notes, GETDATE(), NULL)";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@fkAgent", record.FkAgent);
            cmd.Parameters.AddWithValue("@fkSupervisor", record.FkSupervisor);
            cmd.Parameters.AddWithValue("@fkCreatedBy", record.FkCreatedBy);
            cmd.Parameters.AddWithValue("@fkModifiedBy", (object?)record.FkModifiedBy ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@fkdimErrorCategory", record.FkDimErrorCategory);
            cmd.Parameters.AddWithValue("@DateReviewed", (object?)record.DateReviewed ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DateTouchedByRep", (object?)record.DateTouchedByRep ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@AccountNumber", (object?)record.AccountNumber ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@OrderNumber", (object?)record.OrderNumber ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@OrderType", (object?)record.OrderType ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Supply", (object?)record.Supply ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IsContinueCare", (object?)record.IsContinueCare ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IsPossibleLoopback", (object?)record.IsPossibleLoopback ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IsRepCoached", (object?)record.IsRepCoached ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@TotalAmount", (object?)record.TotalAmount ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@CorrectionAction", (object?)record.CorrectionAction ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Notes", (object?)record.Notes ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        // ??? Dashboard Stats ??????????????????????????????????????????????????????

        public Dictionary<string, int> GetErrorCountByCategory(int? supervisorId = null)
        {
            var dict = new Dictionary<string, int>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var sql = @"
                SELECT ec.ErrorCategory, COUNT(*) AS Cnt
                FROM ftAgentError ae
                LEFT JOIN dimErrorCategory ec ON ae.fkdimErrorCategory = ec.Id
                " + (supervisorId.HasValue ? "WHERE ae.fkSupervisor = @SupId " : "") + @"
                GROUP BY ec.ErrorCategory ORDER BY Cnt DESC";
            using var cmd = new SqlCommand(sql, conn);
            if (supervisorId.HasValue) cmd.Parameters.AddWithValue("@SupId", supervisorId.Value);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                dict[reader.IsDBNull(0) ? "Unknown" : reader.GetString(0)] = reader.GetInt32(1);
            return dict;
        }

        public Dictionary<string, int> GetErrorCountBySeverity(int? supervisorId = null)
        {
            var dict = new Dictionary<string, int>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var sql = @"
                SELECT ec.ErrorSeverity, COUNT(*) AS Cnt
                FROM ftAgentError ae
                LEFT JOIN dimErrorCategory ec ON ae.fkdimErrorCategory = ec.Id
                " + (supervisorId.HasValue ? "WHERE ae.fkSupervisor = @SupId " : "") + @"
                GROUP BY ec.ErrorSeverity ORDER BY Cnt DESC";
            using var cmd = new SqlCommand(sql, conn);
            if (supervisorId.HasValue) cmd.Parameters.AddWithValue("@SupId", supervisorId.Value);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                dict[reader.IsDBNull(0) ? "Unknown" : reader.GetString(0)] = reader.GetInt32(1);
            return dict;
        }

        public Dictionary<string, int> GetErrorCountByAgent(int? supervisorId = null)
        {
            var dict = new Dictionary<string, int>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var sql = @"
                SELECT a.FirstName + ' ' + a.LastName AS AgentName, COUNT(*) AS Cnt
                FROM ftAgentError ae
                LEFT JOIN dimEmployee a ON ae.fkAgent = a.Id
                " + (supervisorId.HasValue ? "WHERE ae.fkSupervisor = @SupId " : "") + @"
                GROUP BY a.FirstName, a.LastName ORDER BY Cnt DESC";
            using var cmd = new SqlCommand(sql, conn);
            if (supervisorId.HasValue) cmd.Parameters.AddWithValue("@SupId", supervisorId.Value);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                dict[reader.IsDBNull(0) ? "Unknown" : reader.GetString(0)] = reader.GetInt32(1);
            return dict;
        }

        public Dictionary<string, int> GetMonthlyErrorTrend(int? supervisorId = null)
        {
            var dict = new Dictionary<string, int>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var sql = @"
                SELECT FORMAT(ae.CreatedAt, 'MMM yyyy') AS Month,
                       YEAR(ae.CreatedAt) * 100 + MONTH(ae.CreatedAt) AS SortKey,
                       COUNT(*) AS Cnt
                FROM ftAgentError ae
                " + (supervisorId.HasValue ? "WHERE ae.fkSupervisor = @SupId " : "") + @"
                GROUP BY FORMAT(ae.CreatedAt, 'MMM yyyy'), YEAR(ae.CreatedAt) * 100 + MONTH(ae.CreatedAt)
                ORDER BY SortKey";
            using var cmd = new SqlCommand(sql, conn);
            if (supervisorId.HasValue) cmd.Parameters.AddWithValue("@SupId", supervisorId.Value);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                dict[reader.IsDBNull(0) ? "Unknown" : reader.GetString(0)] = reader.GetInt32(2);
            return dict;
        }

        public (int Total, int Coached, decimal TotalAmount) GetSummaryStats(int? supervisorId = null)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var sql = @"
                SELECT COUNT(*) AS Total,
                       SUM(CASE WHEN IsRepCoached = 1 THEN 1 ELSE 0 END) AS Coached,
                       ISNULL(SUM(TotalAmount), 0) AS TotalAmount
                FROM ftAgentError ae
                " + (supervisorId.HasValue ? "WHERE ae.fkSupervisor = @SupId" : "");
            using var cmd = new SqlCommand(sql, conn);
            if (supervisorId.HasValue) cmd.Parameters.AddWithValue("@SupId", supervisorId.Value);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
                return (reader.GetInt32(0), reader.GetInt32(1), reader.GetDecimal(2));
            return (0, 0, 0);
        }

        // ??? Mappers ??????????????????????????????????????????????????????????????

        private static Employee MapEmployee(SqlDataReader r) => new()
        {
            Id = r.GetInt32(0),
            SupervisorId = r.IsDBNull(1) ? null : r.GetInt32(1),
            FirstName = r.IsDBNull(2) ? "" : r.GetString(2),
            LastName = r.IsDBNull(3) ? "" : r.GetString(3),
            Email = r.IsDBNull(4) ? "" : r.GetString(4),
            Position = r.IsDBNull(5) ? "" : r.GetString(5),
            Role = r.IsDBNull(6) ? "" : r.GetString(6),
            Department = r.IsDBNull(7) ? "" : r.GetString(7),
            IsActive = !r.IsDBNull(8) && r.GetBoolean(8)
        };

        private static AgentErrorRecord MapAgentError(SqlDataReader r) => new()
        {
            Id = r.GetInt32(0),
            FkAgent = r.GetInt32(1),
            FkSupervisor = r.GetInt32(2),
            FkCreatedBy = r.GetInt32(3),
            FkModifiedBy = r.IsDBNull(4) ? null : r.GetInt32(4),
            FkDimErrorCategory = r.GetInt32(5),
            DateReviewed = r.IsDBNull(6) ? null : r.GetDateTime(6),
            DateTouchedByRep = r.IsDBNull(7) ? null : r.GetDateTime(7),
            AccountNumber = r.IsDBNull(8) ? null : r.GetString(8),
            OrderNumber = r.IsDBNull(9) ? null : r.GetString(9),
            OrderType = r.IsDBNull(10) ? null : r.GetString(10),
            Supply = r.IsDBNull(11) ? null : r.GetString(11),
            IsContinueCare = r.IsDBNull(12) ? null : r.GetBoolean(12),
            IsPossibleLoopback = r.IsDBNull(13) ? null : r.GetBoolean(13),
            IsRepCoached = r.IsDBNull(14) ? null : r.GetBoolean(14),
            TotalAmount = r.IsDBNull(15) ? null : r.GetDecimal(15),
            CorrectionAction = r.IsDBNull(16) ? null : r.GetString(16),
            Notes = r.IsDBNull(17) ? null : r.GetString(17),
            CreatedAt = r.GetDateTime(18),
            ModifiedAt = r.IsDBNull(19) ? null : r.GetDateTime(19),
            AgentName = r.IsDBNull(20) ? "" : r.GetString(20),
            SupervisorName = r.IsDBNull(21) ? "" : r.GetString(21),
            ErrorCategoryName = r.IsDBNull(22) ? "" : r.GetString(22),
            ErrorSeverity = r.IsDBNull(23) ? "" : r.GetString(23)
        };
    }
}
