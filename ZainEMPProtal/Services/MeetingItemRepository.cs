using Microsoft.Data.SqlClient;
using System.Data;
using ZainEMPProtal.Data;
using ZainEMPProtal.Models.KickOffMeeting;

namespace ZainEMPProtal.Services
{
    public interface IMeetingItemRepository
    {
        Task<IEnumerable<MeetingItem>> GetAllAsync();
        Task<IEnumerable<MeetingItem>> GetByRoadmapTeamIdAsync(int roadmapTeamId);
        Task<MeetingItem?> GetByIdAsync(int? id);
        Task<int> CreateAsync(MeetingItem item);
        Task<bool> UpdateAsync(MeetingItem item);
        Task<bool> DeleteAsync(int id);
    }
    public class MeetingItemRepository : IMeetingItemRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly IMeetingFileRepository _fileRepository;

        public MeetingItemRepository(IDbConnectionFactory connectionFactory, IMeetingFileRepository fileRepository)
        {
            _connectionFactory = connectionFactory;
            _fileRepository = fileRepository;
        }

        public async Task<IEnumerable<MeetingItem>> GetAllAsync()
        {
            var items = new List<MeetingItem>();

            using var connection = await _connectionFactory.CreateConnectionAsync();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT 
                    m.Id, m.RoadmapTeamId, m.Title, m.Description, m.MeetingDate, 
                    m.Status, m.UploadedBy, m.UploadedDate, m.QATestingPerson, 
                    m.LastModifiedBy, m.LastModifiedDate,
                    r.TeamName as RoadmapTeamName
                FROM MeetingItems m
                INNER JOIN RoadmapTeams r ON m.RoadmapTeamId = r.Id
                ORDER BY m.UploadedDate DESC";

            using var reader = await ((SqlCommand)command).ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var item = MapToMeetingItem(reader);
                items.Add(item);
            }

            // Load files for each item
            foreach (var item in items)
            {
                item.Files = (await _fileRepository.GetByMeetingItemIdAsync(item.Id)).ToList();
            }

            return items;
        }

        public async Task<IEnumerable<MeetingItem>> GetByRoadmapTeamIdAsync(int roadmapTeamId)
        {
            var items = new List<MeetingItem>();

            using var connection = await _connectionFactory.CreateConnectionAsync();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT 
                    m.Id, m.RoadmapTeamId, m.Title, m.Description, m.MeetingDate, 
                    m.Status, m.UploadedBy, m.UploadedDate, m.QATestingPerson, 
                    m.LastModifiedBy, m.LastModifiedDate,
                    r.TeamName as RoadmapTeamName
                FROM MeetingItems m
                INNER JOIN RoadmapTeams r ON m.RoadmapTeamId = r.Id
                WHERE m.RoadmapTeamId = @RoadmapTeamId
                ORDER BY m.UploadedDate DESC";

            AddParameter(command, "@RoadmapTeamId", roadmapTeamId);

            using var reader = await ((SqlCommand)command).ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var item = MapToMeetingItem(reader);
                items.Add(item);
            }

            foreach (var item in items)
            {
                item.Files = (await _fileRepository.GetByMeetingItemIdAsync(item.Id)).ToList();
            }

            return items;
        }

        public async Task<MeetingItem?> GetByIdAsync(int? id)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT 
                    m.Id, m.RoadmapTeamId, m.Title, m.Description, m.MeetingDate, 
                    m.Status, m.UploadedBy, m.UploadedDate, m.QATestingPerson, 
                    m.LastModifiedBy, m.LastModifiedDate,
                    r.TeamName as RoadmapTeamName
                FROM MeetingItems m
                INNER JOIN RoadmapTeams r ON m.RoadmapTeamId = r.Id
                WHERE m.Id = @Id";

            AddParameter(command, "@Id", id);

            using var reader = await ((SqlCommand)command).ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                var item = MapToMeetingItem(reader);
                item.Files = (await _fileRepository.GetByMeetingItemIdAsync(item.Id)).ToList();
                return item;
            }

            return null;
        }

        public async Task<int> CreateAsync(MeetingItem item)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO MeetingItems 
                (RoadmapTeamId, Title, Description, MeetingDate, Status, UploadedBy, UploadedDate, QATestingPerson)
                VALUES 
                (@RoadmapTeamId, @Title, @Description, @MeetingDate, @Status, @UploadedBy, @UploadedDate, @QATestingPerson);
                SELECT CAST(SCOPE_IDENTITY() as int);";

            AddParameter(command, "@RoadmapTeamId", item.RoadmapTeamId);
            AddParameter(command, "@Title", item.Title);
            AddParameter(command, "@Description", item.Description);
            AddParameter(command, "@MeetingDate", item.MeetingDate);
            AddParameter(command, "@Status", item.Status);
            AddParameter(command, "@UploadedBy", item.UploadedBy);
            AddParameter(command, "@UploadedDate", DateTime.UtcNow);
            AddParameter(command, "@QATestingPerson", item.QATestingPerson);

            var result = await ((SqlCommand)command).ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<bool> UpdateAsync(MeetingItem item)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE MeetingItems 
                SET Title = @Title, 
                    Description = @Description, 
                    MeetingDate = @MeetingDate, 
                    Status = @Status, 
                    QATestingPerson = @QATestingPerson,
                    LastModifiedBy = @LastModifiedBy,
                    LastModifiedDate = @LastModifiedDate
                WHERE Id = @Id";

            AddParameter(command, "@Id", item.Id);
            AddParameter(command, "@Title", item.Title);
            AddParameter(command, "@Description", item.Description);
            AddParameter(command, "@MeetingDate", item.MeetingDate);
            AddParameter(command, "@Status", item.Status);
            AddParameter(command, "@QATestingPerson", item.QATestingPerson);
            AddParameter(command, "@LastModifiedBy", item.LastModifiedBy);
            AddParameter(command, "@LastModifiedDate", DateTime.UtcNow);

            var rowsAffected = await ((SqlCommand)command).ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM MeetingItems WHERE Id = @Id";

            AddParameter(command, "@Id", id);

            var rowsAffected = await ((SqlCommand)command).ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        private MeetingItem MapToMeetingItem(IDataReader reader)
        {
            return new MeetingItem
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                RoadmapTeamId = reader.GetInt32(reader.GetOrdinal("RoadmapTeamId")),
                Title = reader.GetString(reader.GetOrdinal("Title")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                MeetingDate = reader.IsDBNull(reader.GetOrdinal("MeetingDate")) ? null : reader.GetDateTime(reader.GetOrdinal("MeetingDate")),
                Status = reader.GetInt32(reader.GetOrdinal("Status")),
                UploadedBy = reader.GetString(reader.GetOrdinal("UploadedBy")),
                UploadedDate = reader.GetDateTime(reader.GetOrdinal("UploadedDate")),
                QATestingPerson = reader.IsDBNull(reader.GetOrdinal("QATestingPerson")) ? null : reader.GetString(reader.GetOrdinal("QATestingPerson")),
                LastModifiedBy = reader.IsDBNull(reader.GetOrdinal("LastModifiedBy")) ? null : reader.GetString(reader.GetOrdinal("LastModifiedBy")),
                LastModifiedDate = reader.IsDBNull(reader.GetOrdinal("LastModifiedDate")) ? null : reader.GetDateTime(reader.GetOrdinal("LastModifiedDate")),
                RoadmapTeamName = reader.GetString(reader.GetOrdinal("RoadmapTeamName"))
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