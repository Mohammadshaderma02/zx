using Microsoft.Data.SqlClient;
using System.Data;
using ZainEMPProtal.Data;
using ZainEMPProtal.Models.KickOffMeeting;

namespace ZainEMPProtal.Services
{
    public interface IMeetingFileRepository
    {
        Task<IEnumerable<MeetingFile>> GetByMeetingItemIdAsync(int meetingItemId);
        Task<MeetingFile?> GetByIdAsync(int id);
        Task<int> CreateAsync(MeetingFile file);
        Task<bool> DeleteAsync(int id);
    }
    public class MeetingFileRepository : IMeetingFileRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public MeetingFileRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<MeetingFile>> GetByMeetingItemIdAsync(int meetingItemId)
        {
            var files = new List<MeetingFile>();

            using var connection = await _connectionFactory.CreateConnectionAsync();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, MeetingItemId, FileName, FilePath, FileType, FileSize, MimeType, UploadedBy, UploadedDate
                FROM MeetingFiles
                WHERE MeetingItemId = @MeetingItemId
                ORDER BY UploadedDate DESC";

            AddParameter(command, "@MeetingItemId", meetingItemId);

            using var reader = await ((SqlCommand)command).ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                files.Add(MapToMeetingFile(reader));
            }

            return files;
        }

        public async Task<MeetingFile?> GetByIdAsync(int id)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT Id, MeetingItemId, FileName, FilePath, FileType, FileSize, MimeType, UploadedBy, UploadedDate
                FROM MeetingFiles
                WHERE Id = @Id";

            AddParameter(command, "@Id", id);

            using var reader = await ((SqlCommand)command).ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return MapToMeetingFile(reader);
            }

            return null;
        }

        public async Task<int> CreateAsync(MeetingFile file)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();

            using var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO MeetingFiles 
                (MeetingItemId, FileName, FilePath, FileType, FileSize, MimeType, UploadedBy, UploadedDate)
                VALUES 
                (@MeetingItemId, @FileName, @FilePath, @FileType, @FileSize, @MimeType, @UploadedBy, @UploadedDate);
                SELECT CAST(SCOPE_IDENTITY() as int);";

            AddParameter(command, "@MeetingItemId", file.MeetingItemId);
            AddParameter(command, "@FileName", file.FileName);
            AddParameter(command, "@FilePath", file.FilePath);
            AddParameter(command, "@FileType", file.FileType);
            AddParameter(command, "@FileSize", file.FileSize);
            AddParameter(command, "@MimeType", file.MimeType);
            AddParameter(command, "@UploadedBy", file.UploadedBy);
            AddParameter(command, "@UploadedDate", DateTime.UtcNow);

            var result = await ((SqlCommand)command).ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM MeetingFiles WHERE Id = @Id";

            AddParameter(command, "@Id", id);

            var rowsAffected = await ((SqlCommand)command).ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        private MeetingFile MapToMeetingFile(IDataReader reader)
        {
            return new MeetingFile
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                MeetingItemId = reader.GetInt32(reader.GetOrdinal("MeetingItemId")),
                FileName = reader.GetString(reader.GetOrdinal("FileName")),
                FilePath = reader.GetString(reader.GetOrdinal("FilePath")),
                FileType = reader.IsDBNull(reader.GetOrdinal("FileType")) ? null : reader.GetString(reader.GetOrdinal("FileType")),
                FileSize = reader.IsDBNull(reader.GetOrdinal("FileSize")) ? null : reader.GetInt64(reader.GetOrdinal("FileSize")),
                MimeType = reader.IsDBNull(reader.GetOrdinal("MimeType")) ? null : reader.GetString(reader.GetOrdinal("MimeType")),
                UploadedBy = reader.GetString(reader.GetOrdinal("UploadedBy")),
                UploadedDate = reader.GetDateTime(reader.GetOrdinal("UploadedDate"))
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