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
        Task<PaginatedFileResult> SearchFilesAsync(FileSearchRequest request, string userRole, string userName);
        Task<FileStatistics> GetFileStatisticsAsync(string? teamFilter = null);
        Task<int> LogFileTransactionAsync(FileTransactionLog log);
        Task<List<FileTransactionLog>> GetFileTransactionLogsAsync(int? fileId = null, int pageNumber = 1, int pageSize = 50);
        Task<BulkFileOperationResult> BulkDeleteFilesAsync(List<int> fileIds, string performedBy);
        Task<List<MeetingFileDto>> GetFilesByUserAsync(string userName, bool isManager);
        Task<MeetingFileDto?> GetFileDtoByIdAsync(int id, string userName, bool isManager);
    }
    public class MeetingFileRepository : IMeetingFileRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly ILogger<MeetingFileRepository> _logger;

        public MeetingFileRepository(IDbConnectionFactory connectionFactory, ILogger<MeetingFileRepository> logger)
        {
            _connectionFactory = connectionFactory;
            _logger = logger;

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
        /// <summary>
        /// Advanced file search with pagination and filtering based on user role
        /// </summary>
        public async Task<PaginatedFileResult> SearchFilesAsync(
            FileSearchRequest request,
            string userRole,
            string userName)
        {
            try
            {
                using var connection = await _connectionFactory.CreateConnectionAsync();

                var whereConditions = new List<string>();
                var parameters = new List<SqlParameter>();

                // Role-based filtering
                if (userRole.ToLower() == "member")
                {
                    whereConditions.Add("LOWER(f.UploadedBy) = LOWER(@UserName)");
                    parameters.Add(new SqlParameter("@UserName", userName));
                }
                else if (userRole.ToLower() == "manager" && request.TeamId.HasValue)
                {
                    whereConditions.Add("rt.Id = @TeamId");
                    parameters.Add(new SqlParameter("@TeamId", request.TeamId.Value));
                }

                // Additional filters
                if (request.MeetingItemId.HasValue)
                {
                    whereConditions.Add("f.MeetingItemId = @MeetingItemId");
                    parameters.Add(new SqlParameter("@MeetingItemId", request.MeetingItemId.Value));
                }

                if (!string.IsNullOrWhiteSpace(request.FileName))
                {
                    whereConditions.Add("f.FileName LIKE @FileName");
                    parameters.Add(new SqlParameter("@FileName", $"%{request.FileName}%"));
                }

                if (!string.IsNullOrWhiteSpace(request.FileType))
                {
                    whereConditions.Add("f.FileType = @FileType");
                    parameters.Add(new SqlParameter("@FileType", request.FileType));
                }

                if (!string.IsNullOrWhiteSpace(request.UploadedBy))
                {
                    whereConditions.Add("f.UploadedBy LIKE @UploadedBy");
                    parameters.Add(new SqlParameter("@UploadedBy", $"%{request.UploadedBy}%"));
                }

                if (request.UploadedFrom.HasValue)
                {
                    whereConditions.Add("f.UploadedDate >= @UploadedFrom");
                    parameters.Add(new SqlParameter("@UploadedFrom", request.UploadedFrom.Value));
                }

                if (request.UploadedTo.HasValue)
                {
                    whereConditions.Add("f.UploadedDate <= @UploadedTo");
                    parameters.Add(new SqlParameter("@UploadedTo", request.UploadedTo.Value));
                }

                var whereClause = whereConditions.Any() ? "WHERE " + string.Join(" AND ", whereConditions) : "";

                // Count query
                var countSql = $@"
                    SELECT COUNT(*) 
                    FROM MeetingFiles f
                    INNER JOIN MeetingItems mi ON f.MeetingItemId = mi.Id
                    INNER JOIN RoadmapTeams rt ON mi.RoadmapTeamId = rt.Id
                    {whereClause}";

                var countCommand = new SqlCommand(countSql, (SqlConnection)connection);
                foreach (var param in parameters)
                {
                    countCommand.Parameters.Add(new SqlParameter(param.ParameterName, param.Value));
                }

                var totalCount = (int)await countCommand.ExecuteScalarAsync();

                // Data query with pagination
                var validSortColumns = new[] { "UploadedDate", "FileName", "FileSize", "FileType" };
                var sortColumn = validSortColumns.Contains(request.SortBy) ? request.SortBy : "UploadedDate";
                var sortDirection = request.SortDirection.ToLower() == "asc" ? "ASC" : "DESC";

                var offset = (request.PageNumber - 1) * request.PageSize;

                var dataSql = $@"
                    SELECT 
                        f.Id, f.MeetingItemId, f.FileName, f.FilePath, f.FileType, 
                        f.FileSize, f.MimeType, f.UploadedBy, f.UploadedDate,
                        mi.Title AS MeetingItemTitle,
                        rt.Id AS RoadmapTeamId,
                        rt.TeamName AS RoadmapTeamName
                    FROM MeetingFiles f
                    INNER JOIN MeetingItems mi ON f.MeetingItemId = mi.Id
                    INNER JOIN RoadmapTeams rt ON mi.RoadmapTeamId = rt.Id
                    {whereClause}
                    ORDER BY f.{sortColumn} {sortDirection}
                    OFFSET @Offset ROWS 
                    FETCH NEXT @PageSize ROWS ONLY";

                var dataCommand = new SqlCommand(dataSql, (SqlConnection)connection);
                foreach (var param in parameters)
                {
                    dataCommand.Parameters.Add(new SqlParameter(param.ParameterName, param.Value));
                }
                dataCommand.Parameters.Add(new SqlParameter("@Offset", offset));
                dataCommand.Parameters.Add(new SqlParameter("@PageSize", request.PageSize));

                var files = new List<MeetingFileDto>();
                using var reader = await dataCommand.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var file = new MeetingFileDto
                    {
                        Id = reader.GetInt32("Id"),
                        MeetingItemId = reader.GetInt32("MeetingItemId"),
                        MeetingItemTitle = reader.GetString("MeetingItemTitle"),
                        RoadmapTeamId = reader.GetInt32("RoadmapTeamId"),
                        RoadmapTeamName = reader.GetString("RoadmapTeamName"),
                        FileName = reader.GetString("FileName"),
                        FilePath = reader.GetString("FilePath"),
                        FileType = reader.IsDBNull("FileType") ? "" : reader.GetString("FileType"),
                        FileSize = reader.IsDBNull("FileSize") ? null : reader.GetInt64("FileSize"),
                        MimeType = reader.IsDBNull("MimeType") ? "" : reader.GetString("MimeType"),
                        UploadedBy = reader.GetString("UploadedBy"),
                        UploadedDate = reader.GetDateTime("UploadedDate"),
                        StreamUrl = $"/api/kickoff/files/streamVideo/{reader.GetInt32("Id")}",
                        DownloadUrl = $"/api/kickoff/files/download/{reader.GetInt32("Id")}",
                        CanDelete = userName.ToLower() == reader.GetString("UploadedBy").ToLower() || userRole.ToLower() == "manager",
                        CanEdit = userName.ToLower() == reader.GetString("UploadedBy").ToLower() || userRole.ToLower() == "manager"
                    };

                    if (file.FileSize.HasValue)
                    {
                        file.FileSizeFormatted = FormatFileSize(file.FileSize.Value);
                    }

                    files.Add(file);
                }

                return new PaginatedFileResult
                {
                    Files = files,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SearchFilesAsync");
                throw;
            }
        }

        /// <summary>
        /// Get file statistics for dashboard
        /// </summary>
        public async Task<FileStatistics> GetFileStatisticsAsync(string? teamFilter = null)
        {
            try
            {
                using var connection = await _connectionFactory.CreateConnectionAsync();

                var teamFilterClause = string.IsNullOrEmpty(teamFilter) ? "" : "WHERE rt.Id = @TeamId";
                var teamParam = string.IsNullOrEmpty(teamFilter) ? null : new SqlParameter("@TeamId", int.Parse(teamFilter));

                var sql = $@"
                    SELECT 
                        COUNT(*) AS TotalFiles,
                        SUM(CASE WHEN f.FileType = 'Video' THEN 1 ELSE 0 END) AS VideoFiles,
                        SUM(CASE WHEN f.FileType = 'Document' THEN 1 ELSE 0 END) AS DocumentFiles,
                        SUM(CASE WHEN f.FileType = 'Image' THEN 1 ELSE 0 END) AS ImageFiles,
                        SUM(CASE WHEN f.FileType = 'Other' THEN 1 ELSE 0 END) AS OtherFiles,
                        ISNULL(SUM(f.FileSize), 0) AS TotalStorageUsed,
                        SUM(CASE WHEN CAST(f.UploadedDate AS DATE) = CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END) AS FilesUploadedToday,
                        SUM(CASE WHEN f.UploadedDate >= DATEADD(DAY, -7, GETDATE()) THEN 1 ELSE 0 END) AS FilesUploadedThisWeek,
                        SUM(CASE WHEN f.UploadedDate >= DATEADD(MONTH, -1, GETDATE()) THEN 1 ELSE 0 END) AS FilesUploadedThisMonth
                    FROM MeetingFiles f
                    INNER JOIN MeetingItems mi ON f.MeetingItemId = mi.Id
                    INNER JOIN RoadmapTeams rt ON mi.RoadmapTeamId = rt.Id
                    {teamFilterClause}";

                var command = new SqlCommand(sql, (SqlConnection)connection);
                if (teamParam != null)
                {
                    command.Parameters.Add(teamParam);
                }

                var stats = new FileStatistics();
                using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    stats.TotalFiles = reader.GetInt32("TotalFiles");
                    stats.VideoFiles = reader.GetInt32("VideoFiles");
                    stats.DocumentFiles = reader.GetInt32("DocumentFiles");
                    stats.ImageFiles = reader.GetInt32("ImageFiles");
                    stats.OtherFiles = reader.GetInt32("OtherFiles");
                    stats.TotalStorageUsed = reader.GetInt64("TotalStorageUsed");
                    stats.TotalStorageFormatted = FormatFileSize(stats.TotalStorageUsed);
                    stats.FilesUploadedToday = reader.GetInt32("FilesUploadedToday");
                    stats.FilesUploadedThisWeek = reader.GetInt32("FilesUploadedThisWeek");
                    stats.FilesUploadedThisMonth = reader.GetInt32("FilesUploadedThisMonth");
                }

                // Get top uploaders
                await reader.CloseAsync();
                var topUploadersSql = $@"
                    SELECT TOP 10
                        f.UploadedBy,
                        f.UploadedBy AS UploaderName,
                        COUNT(*) AS FileCount,
                        ISNULL(SUM(f.FileSize), 0) AS TotalSize
                    FROM MeetingFiles f
                    INNER JOIN MeetingItems mi ON f.MeetingItemId = mi.Id
                    INNER JOIN RoadmapTeams rt ON mi.RoadmapTeamId = rt.Id
                    {teamFilterClause}
                    GROUP BY f.UploadedBy
                    ORDER BY FileCount DESC";

                var topUploadersCommand = new SqlCommand(topUploadersSql, (SqlConnection)connection);
                if (teamParam != null)
                {
                    topUploadersCommand.Parameters.Add(new SqlParameter("@TeamId", teamParam.Value));
                }

                using var topUploadersReader = await topUploadersCommand.ExecuteReaderAsync();
                while (await topUploadersReader.ReadAsync())
                {
                    stats.TopUploaders.Add(new TopUploader
                    {
                        UploadedBy = topUploadersReader.GetString("UploadedBy"),
                        UploaderName = topUploadersReader.GetString("UploaderName"),
                        FileCount = topUploadersReader.GetInt32("FileCount"),
                        TotalSize = topUploadersReader.GetInt64("TotalSize"),
                        TotalSizeFormatted = FormatFileSize(topUploadersReader.GetInt64("TotalSize"))
                    });
                }

                return stats;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetFileStatisticsAsync");
                throw;
            }
        }

        /// <summary>
        /// Log file transaction for audit trail
        /// </summary>
        public async Task<int> LogFileTransactionAsync(FileTransactionLog log)
        {
            try
            {
                using var connection = await _connectionFactory.CreateConnectionAsync();

                var sql = @"
                    INSERT INTO FileTransactionLogs 
                    (FileId, Action, PerformedBy, PerformedAt, IpAddress, UserAgent, AdditionalInfo)
                    VALUES 
                    (@FileId, @Action, @PerformedBy, @PerformedAt, @IpAddress, @UserAgent, @AdditionalInfo);
                    SELECT CAST(SCOPE_IDENTITY() as int);";

                var command = new SqlCommand(sql, (SqlConnection)connection);
                command.Parameters.AddWithValue("@FileId", log.FileId);
                command.Parameters.AddWithValue("@Action", log.Action);
                command.Parameters.AddWithValue("@PerformedBy", log.PerformedBy);
                command.Parameters.AddWithValue("@PerformedAt", log.PerformedAt);
                command.Parameters.AddWithValue("@IpAddress", (object?)log.IpAddress ?? DBNull.Value);
                command.Parameters.AddWithValue("@UserAgent", (object?)log.UserAgent ?? DBNull.Value);
                command.Parameters.AddWithValue("@AdditionalInfo", (object?)log.AdditionalInfo ?? DBNull.Value);

                var result = await command.ExecuteScalarAsync();
                return Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in LogFileTransactionAsync");
                throw;
            }
        }

        /// <summary>
        /// Get file transaction logs with pagination
        /// </summary>
        public async Task<List<FileTransactionLog>> GetFileTransactionLogsAsync(
            int? fileId = null,
            int pageNumber = 1,
            int pageSize = 50)
        {
            try
            {
                using var connection = await _connectionFactory.CreateConnectionAsync();

                var whereClause = fileId.HasValue ? "WHERE FileId = @FileId" : "";
                var offset = (pageNumber - 1) * pageSize;

                var sql = $@"
                    SELECT Id, FileId, Action, PerformedBy, PerformedAt, IpAddress, UserAgent, AdditionalInfo
                    FROM FileTransactionLogs
                    {whereClause}
                    ORDER BY PerformedAt DESC
                    OFFSET @Offset ROWS 
                    FETCH NEXT @PageSize ROWS ONLY";

                var command = new SqlCommand(sql, (SqlConnection)connection);
                if (fileId.HasValue)
                {
                    command.Parameters.AddWithValue("@FileId", fileId.Value);
                }
                command.Parameters.AddWithValue("@Offset", offset);
                command.Parameters.AddWithValue("@PageSize", pageSize);

                var logs = new List<FileTransactionLog>();
                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    logs.Add(new FileTransactionLog
                    {
                        Id = reader.GetInt32("Id"),
                        FileId = reader.GetInt32("FileId"),
                        Action = reader.GetString("Action"),
                        PerformedBy = reader.GetString("PerformedBy"),
                        PerformedAt = reader.GetDateTime("PerformedAt"),
                        IpAddress = reader.IsDBNull("IpAddress") ? null : reader.GetString("IpAddress"),
                        UserAgent = reader.IsDBNull("UserAgent") ? null : reader.GetString("UserAgent"),
                        AdditionalInfo = reader.IsDBNull("AdditionalInfo") ? null : reader.GetString("AdditionalInfo")
                    });
                }

                return logs;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetFileTransactionLogsAsync");
                throw;
            }
        }

        /// <summary>
        /// Bulk delete files with validation
        /// </summary>
        public async Task<BulkFileOperationResult> BulkDeleteFilesAsync(List<int> fileIds, string performedBy)
        {
            var result = new BulkFileOperationResult();

            try
            {
                using var connection = await _connectionFactory.CreateConnectionAsync();

                foreach (var fileId in fileIds)
                {
                    try
                    {
                        // Get file info
                        var fileInfo = await GetByIdAsync(fileId);
                        if (fileInfo == null)
                        {
                            result.FailureCount++;
                            result.Errors.Add($"File ID {fileId}: Not found");
                            continue;
                        }

                        // Delete physical file
                        if (System.IO.File.Exists(fileInfo.FilePath))
                        {
                            System.IO.File.Delete(fileInfo.FilePath);
                        }

                        // Delete database record
                        var deleteSql = "DELETE FROM MeetingFiles WHERE Id = @Id";
                        var deleteCommand = new SqlCommand(deleteSql, (SqlConnection)connection);
                        deleteCommand.Parameters.AddWithValue("@Id", fileId);
                        await deleteCommand.ExecuteNonQueryAsync();

                        // Log transaction
                        await LogFileTransactionAsync(new FileTransactionLog
                        {
                            FileId = fileId,
                            Action = "Bulk Delete",
                            PerformedBy = performedBy,
                            PerformedAt = DateTime.UtcNow
                        });

                        result.SuccessCount++;
                    }
                    catch (Exception ex)
                    {
                        result.FailureCount++;
                        result.Errors.Add($"File ID {fileId}: {ex.Message}");
                        _logger.LogError(ex, "Error deleting file {FileId}", fileId);
                    }
                }

                result.Message = $"Deleted {result.SuccessCount} files, {result.FailureCount} failures";
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in BulkDeleteFilesAsync");
                throw;
            }
        }

        /// <summary>
        /// Get files by user based on role
        /// </summary>
        public async Task<List<MeetingFileDto>> GetFilesByUserAsync(string userName, bool isManager)
        {
            try
            {
                using var connection = await _connectionFactory.CreateConnectionAsync();

                var whereClause = isManager ? "" : "WHERE LOWER(f.UploadedBy) = LOWER(@UserName)";

                var sql = $@"
                    SELECT 
                        f.Id, f.MeetingItemId, f.FileName, f.FilePath, f.FileType, 
                        f.FileSize, f.MimeType, f.UploadedBy, f.UploadedDate,
                        mi.Title AS MeetingItemTitle,
                        rt.Id AS RoadmapTeamId,
                        rt.TeamName AS RoadmapTeamName
                    FROM MeetingFiles f
                    INNER JOIN MeetingItems mi ON f.MeetingItemId = mi.Id
                    INNER JOIN RoadmapTeams rt ON mi.RoadmapTeamId = rt.Id
                    {whereClause}
                    ORDER BY f.UploadedDate DESC";

                var command = new SqlCommand(sql, (SqlConnection)connection);
                if (!isManager)
                {
                    command.Parameters.AddWithValue("@UserName", userName);
                }

                var files = new List<MeetingFileDto>();
                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var file = new MeetingFileDto
                    {
                        Id = reader.GetInt32("Id"),
                        MeetingItemId = reader.GetInt32("MeetingItemId"),
                        MeetingItemTitle = reader.GetString("MeetingItemTitle"),
                        RoadmapTeamId = reader.GetInt32("RoadmapTeamId"),
                        RoadmapTeamName = reader.GetString("RoadmapTeamName"),
                        FileName = reader.GetString("FileName"),
                        FilePath = reader.GetString("FilePath"),
                        FileType = reader.IsDBNull("FileType") ? "" : reader.GetString("FileType"),
                        FileSize = reader.IsDBNull("FileSize") ? null : reader.GetInt64("FileSize"),
                        MimeType = reader.IsDBNull("MimeType") ? "" : reader.GetString("MimeType"),
                        UploadedBy = reader.GetString("UploadedBy"),
                        UploadedDate = reader.GetDateTime("UploadedDate"),
                        StreamUrl = $"/api/kickoff/files/stream/{reader.GetInt32("Id")}",
                        DownloadUrl = $"/api/kickoff/files/download/{reader.GetInt32("Id")}",
                        CanDelete = userName.ToLower() == reader.GetString("UploadedBy").ToLower() || isManager,
                        CanEdit = userName.ToLower() == reader.GetString("UploadedBy").ToLower() || isManager
                    };

                    if (file.FileSize.HasValue)
                    {
                        file.FileSizeFormatted = FormatFileSize(file.FileSize.Value);
                    }

                    files.Add(file);
                }

                return files;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetFilesByUserAsync");
                throw;
            }
        }

        /// <summary>
        /// Get file DTO by ID with user permissions
        /// </summary>
        public async Task<MeetingFileDto?> GetFileDtoByIdAsync(int id, string userName, bool isManager)
        {
            try
            {
                using var connection = await _connectionFactory.CreateConnectionAsync();

                var sql = @"
                    SELECT 
                        f.Id, f.MeetingItemId, f.FileName, f.FilePath, f.FileType, 
                        f.FileSize, f.MimeType, f.UploadedBy, f.UploadedDate,
                        mi.Title AS MeetingItemTitle,
                        rt.Id AS RoadmapTeamId,
                        rt.TeamName AS RoadmapTeamName
                    FROM MeetingFiles f
                    INNER JOIN MeetingItems mi ON f.MeetingItemId = mi.Id
                    INNER JOIN RoadmapTeams rt ON mi.RoadmapTeamId = rt.Id
                    WHERE f.Id = @Id";

                var command = new SqlCommand(sql, (SqlConnection)connection);
                command.Parameters.AddWithValue("@Id", id);

                using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    var file = new MeetingFileDto
                    {
                        Id = reader.GetInt32("Id"),
                        MeetingItemId = reader.GetInt32("MeetingItemId"),
                        MeetingItemTitle = reader.GetString("MeetingItemTitle"),
                        RoadmapTeamId = reader.GetInt32("RoadmapTeamId"),
                        RoadmapTeamName = reader.GetString("RoadmapTeamName"),
                        FileName = reader.GetString("FileName"),
                        FilePath = reader.GetString("FilePath"),
                        FileType = reader.IsDBNull("FileType") ? "" : reader.GetString("FileType"),
                        FileSize = reader.IsDBNull("FileSize") ? null : reader.GetInt64("FileSize"),
                        MimeType = reader.IsDBNull("MimeType") ? "" : reader.GetString("MimeType"),
                        UploadedBy = reader.GetString("UploadedBy"),
                        UploadedDate = reader.GetDateTime("UploadedDate"),
                        StreamUrl = $"/api/kickoff/files/stream/{reader.GetInt32("Id")}",
                        DownloadUrl = $"/api/kickoff/files/download/{reader.GetInt32("Id")}",
                        CanDelete = userName.ToLower() == reader.GetString("UploadedBy").ToLower() || isManager,
                        CanEdit = userName.ToLower() == reader.GetString("UploadedBy").ToLower() || isManager
                    };

                    if (file.FileSize.HasValue)
                    {
                        file.FileSizeFormatted = FormatFileSize(file.FileSize.Value);
                    }

                    return file;
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetFileDtoByIdAsync");
                throw;
            }
        }

        private string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            double len = bytes;
            int order = 0;

            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }

            return $"{len:0.##} {sizes[order]}";
        }
    }
}
