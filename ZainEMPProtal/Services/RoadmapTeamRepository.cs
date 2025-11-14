using Microsoft.Data.SqlClient;
using System.Data;
using ZainEMPProtal.Data;
using ZainEMPProtal.Models.KickOffMeeting;

namespace ZainEMPProtal.Services
{
    public interface IRoadmapTeamRepository
    {
        Task<IEnumerable<RoadmapTeam>> GetAllAsync();
        Task<RoadmapTeam?> GetByIdAsync(int id);
        Task<int> CreateAsync(RoadmapTeam team);
        Task<bool> UpdateAsync(RoadmapTeam team);
        Task<bool> DeleteAsync(int id);
    }
    public class RoadmapTeamRepository : IRoadmapTeamRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public RoadmapTeamRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<RoadmapTeam>> GetAllAsync()
        {
            var teams = new List<RoadmapTeam>();

            using var connection = await _connectionFactory.CreateConnectionAsync();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, TeamName, FolderPath, Description, IsActive, CreatedDate, CreatedBy 
                FROM RoadmapTeams 
                WHERE IsActive = 1
                ORDER BY TeamName";

            using var reader = await ((SqlCommand)command).ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                teams.Add(MapToRoadmapTeam(reader));
            }

            return teams;
        }

        public async Task<RoadmapTeam?> GetByIdAsync(int id)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, TeamName, FolderPath, Description, IsActive, CreatedDate, CreatedBy 
                FROM RoadmapTeams 
                WHERE Id = @Id";

            var parameter = command.CreateParameter();
            parameter.ParameterName = "@Id";
            parameter.Value = id;
            command.Parameters.Add(parameter);

            using var reader = await ((SqlCommand)command).ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return MapToRoadmapTeam(reader);
            }

            return null;
        }

        public async Task<int> CreateAsync(RoadmapTeam team)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO RoadmapTeams (TeamName, FolderPath, Description, IsActive, CreatedDate, CreatedBy)
                VALUES (@TeamName, @FolderPath, @Description, @IsActive, @CreatedDate, @CreatedBy);
                SELECT CAST(SCOPE_IDENTITY() as int);";

            AddParameter(command, "@TeamName", team.TeamName);
            AddParameter(command, "@FolderPath", team.FolderPath);
            AddParameter(command, "@Description", team.Description);
            AddParameter(command, "@IsActive", team.IsActive);
            AddParameter(command, "@CreatedDate", DateTime.UtcNow);
            AddParameter(command, "@CreatedBy", team.CreatedBy);

            var result = await ((SqlCommand)command).ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<bool> UpdateAsync(RoadmapTeam team)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE RoadmapTeams 
                SET TeamName = @TeamName, 
                    FolderPath = @FolderPath, 
                    Description = @Description, 
                    IsActive = @IsActive
                WHERE Id = @Id";

            AddParameter(command, "@Id", team.Id);
            AddParameter(command, "@TeamName", team.TeamName);
            AddParameter(command, "@FolderPath", team.FolderPath);
            AddParameter(command, "@Description", team.Description);
            AddParameter(command, "@IsActive", team.IsActive);

            var rowsAffected = await ((SqlCommand)command).ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM RoadmapTeams WHERE Id = @Id";

            AddParameter(command, "@Id", id);

            var rowsAffected = await ((SqlCommand)command).ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        private RoadmapTeam MapToRoadmapTeam(IDataReader reader)
        {
            return new RoadmapTeam
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                TeamName = reader.GetString(reader.GetOrdinal("TeamName")),
                FolderPath = reader.GetString(reader.GetOrdinal("FolderPath")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                CreatedBy = reader.IsDBNull(reader.GetOrdinal("CreatedBy")) ? null : reader.GetString(reader.GetOrdinal("CreatedBy"))
            };
        }

        private void AddParameter(IDbCommand command, string name, object? value)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }
    }
}