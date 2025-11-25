using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZainEMPProtal.Attributes;
using ZainEMPProtal.Models.KickOffMeeting;
using ZainEMPProtal.Services;

namespace ZainEMPProtal.KickOffMeetingController
{
    [ApiController]
    [Route("api/kickoff/[controller]")]
    public class FilesController : ControllerBase
    {
        private readonly IMeetingFileRepository _fileRepository;
        private readonly IMeetingItemRepository _itemRepository;
        private readonly IRoadmapTeamRepository _teamRepository;
        private readonly IFileService _fileService;
        private readonly ILogger<FilesController> _logger;

        public FilesController(
            IMeetingFileRepository fileRepository,
            IMeetingItemRepository itemRepository,
            IRoadmapTeamRepository teamRepository,
            IFileService fileService,
            ILogger<FilesController> logger)
        {
            _fileRepository = fileRepository;
            _itemRepository = itemRepository;
            _teamRepository = teamRepository;
            _fileService = fileService;
            _logger = logger;
        }

        /// <summary>
        /// Get all files for a specific meeting item
        /// </summary>
        [HttpGet("meeting/{meetingItemId}")]
        [ProducesResponseType(typeof(IEnumerable<MeetingFile>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<MeetingFile>>> GetByMeetingItem(int meetingItemId)
        {
            try
            {
                var files = await _fileRepository.GetByMeetingItemIdAsync(meetingItemId);
                return Ok(files);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving files for meeting item {meetingItemId}");
                return StatusCode(500, "An error occurred while retrieving files");
            }
        }

        /// <summary>
        /// Get a specific file by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(MeetingFile), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MeetingFile>> GetById(int id)
        {
            try
            {
                var file = await _fileRepository.GetByIdAsync(id);
                if (file == null)
                {
                    return NotFound($"File with ID {id} not found");
                }
                return Ok(file);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving file {id}");
                return StatusCode(500, "An error occurred while retrieving the file");
            }
        }

        /// <summary>
        /// Upload a file for a meeting item
        /// Files will be organized in subfolders: Videos, Documents, Images, Others
        /// </summary>
        [HttpPost("uploadfile/{meetingItemId}")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(MeetingFile), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MeetingFile>> Upload(
            int? meetingItemId,
              [FromForm] MeetingFileUploadRequest model)

        {
            try
            {
                if (model.File == null || model.File.Length == 0)
                {
                    return BadRequest("No file uploaded");
                }

                if (string.IsNullOrWhiteSpace(model.UploadedBy))
                {
                    return BadRequest("UploadedBy is required");
                }
                model.UploadedBy = model.UploadedBy.ToLower();
               // Verify meeting item exists
               var meetingItem = await _itemRepository.GetByIdAsync(meetingItemId);
                if (meetingItem == null)
                {
                    return NotFound($"Meeting item with ID {meetingItemId} not found");
                }

                // Get team folder path
                var team = await _teamRepository.GetByIdAsync(meetingItem.RoadmapTeamId);
                if (team == null)
                {
                    return NotFound($"Roadmap team not found");
                }

                // Create a dedicated folder for this meeting item
                var meetingFolderPath = _fileService.CreateMeetingItemFolder(
                    team.FolderPath,
                    meetingItemId,
                    meetingItem.Title);

                _logger.LogInformation($"Saving file to meeting folder: {meetingFolderPath}");

                // Save file to network path (will be organized in subfolders)
                var filePath = await _fileService.SaveFileAsync(model.File, meetingFolderPath, model.UploadedBy, meetingItemId);
                var fileSize = _fileService.GetFileSize(filePath);
                var contentType = _fileService.GetContentType(model.File.FileName);
                var fileType = _fileService.IsVideoFile(model.File.FileName) ? "Video" :
                              _fileService.IsPdfFile(model.File.FileName) ? "Document" :
                              _fileService.IsImageFile(model.File.FileName) ? "Image" : "Other";

                // Save file metadata to database
                var meetingFile = new MeetingFile
                {
                    MeetingItemId = meetingItemId,
                    FileName = model.File.FileName,
                    FilePath = filePath,
                    FileType = fileType,
                    FileSize = fileSize,
                    MimeType = contentType,
                    UploadedBy = model.UploadedBy
                };

                var id = await _fileRepository.CreateAsync(meetingFile);
                meetingFile.Id = id;

                _logger.LogInformation($"File uploaded successfully. ID: {id}, Path: {filePath}");

                return CreatedAtAction(nameof(GetById), new { id }, meetingFile);
            }
            catch (IOException ex)
            {
                _logger.LogError(ex, $"IO Error uploading file for meeting item {meetingItemId}");
                return StatusCode(500, $"Network or file system error: {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error uploading file for meeting item {meetingItemId}");
                return StatusCode(500, $"An error occurred while uploading the file: {ex.Message}");
            }
        }

        /// <summary>
        /// Download a file
        /// </summary>
        [HttpGet("download/{id}")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Download(int id)
        {
            try
            {
                var fileRecord = await _fileRepository.GetByIdAsync(id);
                if (fileRecord == null)
                {
                    return NotFound($"File with ID {id} not found");
                }

                var (fileBytes, contentType, fileName) = await _fileService.GetFileAsync(fileRecord.FilePath);

                return File(fileBytes, contentType, fileName);
            }
            catch (FileNotFoundException)
            {
                return NotFound("File not found on disk");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error downloading file {id}");
                return StatusCode(500, "An error occurred while downloading the file");
            }
        }

        /// <summary>
        /// Stream a video file with range support for video players
        /// </summary>
        [HttpGet("streamFile/{id}")]
        [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Stream(int id)
        {
            try
            {
                var fileRecord = await _fileRepository.GetByIdAsync(id);
                if (fileRecord == null)
                {
                    return NotFound($"File with ID {id} not found");
                }

                if (!_fileService.IsVideoFile(fileRecord.FileName))
                {
                    return BadRequest("File is not a video");
                }

                var filePath = fileRecord.FilePath;
                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound("File not found on disk");
                }

                var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                var contentType = _fileService.GetContentType(fileRecord.FileName);

                return File(stream, contentType, enableRangeProcessing: true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error streaming file {id}");
                return StatusCode(500, "An error occurred while streaming the file");
            }
        }

        ///// <summary>
        ///// Delete a file (removes from disk and database)
        ///// </summary>
        //[HttpDelete("{id}")]
        //[ProducesResponseType(StatusCodes.Status204NoContent)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //public async Task<ActionResult> Delete(int id)
        //{
        //    try
        //    {
        //        var fileRecord = await _fileRepository.GetByIdAsync(id);
        //        if (fileRecord == null)
        //        {
        //            return NotFound($"File with ID {id} not found");
        //        }

        //        // Delete physical file
        //        await _fileService.DeleteFileAsync(fileRecord.FilePath);

        //        // Delete database record
        //        var deleted = await _fileRepository.DeleteAsync(id);
        //        if (!deleted)
        //        {
        //            return StatusCode(500, "Failed to delete file record");
        //        }

        //        return NoContent();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, $"Error deleting file {id}");
        //        return StatusCode(500, "An error occurred while deleting the file");
        //    }
        //}
        /// <summary>
        /// Advanced file search with filtering and pagination
        /// Role-based access: Members see only their files, Managers see team files
        /// </summary>
        [HttpPost("search")]
        [ProducesResponseType(typeof(PaginatedFileResult), StatusCodes.Status200OK)]
        public async Task<ActionResult<PaginatedFileResult>> SearchFiles([FromBody] FileSearchRequest request)
        {
            try
            {
                var userName = User.Identity?.Name ?? "unknown";

                // Determine user role (you can enhance this with your actual role system)
                var userRole = User.IsInRole("Manager") ? "manager" : "member";

                _logger.LogInformation("File search requested by {UserName} with role {UserRole}", userName, userRole);

                var result = await _fileRepository.SearchFilesAsync(request, userRole, userName);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SearchFiles");
                return StatusCode(500, "An error occurred while searching files");
            }
        }

        /// <summary>
        /// Get file statistics for dashboard
        /// </summary>
        [HttpGet("statistics")]
        [ProducesResponseType(typeof(FileStatistics), StatusCodes.Status200OK)]
        public async Task<ActionResult<FileStatistics>> GetStatistics([FromQuery] string? teamId = null)
        {
            try
            {
                var stats = await _fileRepository.GetFileStatisticsAsync(teamId);
                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting file statistics");
                return StatusCode(500, "An error occurred while retrieving statistics");
            }
        }

        /// <summary>
        /// Get all files for current user based on role
        /// </summary>
        [HttpGet("my-files")]
        [ProducesResponseType(typeof(List<MeetingFileDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<MeetingFileDto>>> GetMyFiles()
        {
            try
            {
                var userName = User.Identity?.Name ?? "unknown";
                var isManager = User.IsInRole("Manager");

                var files = await _fileRepository.GetFilesByUserAsync(userName, isManager);
                return Ok(files);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user files");
                return StatusCode(500, "An error occurred while retrieving files");
            }
        }

        /// <summary>
        /// Get file by ID with detailed information
        /// </summary>
        [HttpGet("{id}/details")]
        [ProducesResponseType(typeof(MeetingFileDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MeetingFileDto>> GetFileDetails(int id)
        {
            try
            {
                var userName = User.Identity?.Name ?? "unknown";
                var isManager = User.IsInRole("Manager");

                var file = await _fileRepository.GetFileDtoByIdAsync(id, userName, isManager);

                if (file == null)
                {
                    return NotFound($"File with ID {id} not found");
                }

                // Log view transaction
                await _fileRepository.LogFileTransactionAsync(new FileTransactionLog
                {
                    FileId = id,
                    Action = "View",
                    PerformedBy = userName,
                    PerformedAt = DateTime.UtcNow,
                    IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                    UserAgent = Request.Headers["User-Agent"].ToString()
                });

                return Ok(file);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving file details {id}");
                return StatusCode(500, "An error occurred while retrieving file details");
            }
        }

        /// <summary>
        /// Upload file with automatic large file detection
        /// Files over 100MB are processed in background with email notification
        /// </summary>
        [HttpPost("upload/{meetingItemId}")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(500_000_000)] // 500MB limit
        [ProducesResponseType(typeof(MeetingFile), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status202Accepted)]
        public async Task<ActionResult> Upload(
            int meetingItemId,
            [FromForm] MeetingFileUploadRequest model)
        {
            try
            {
                if (model.File == null || model.File.Length == 0)
                {
                    return BadRequest("No file uploaded");
                }

                var userName = model.UploadedBy;
                model.UploadedBy = userName.ToLower();

                // Verify meeting item exists
                var meetingItem = await _itemRepository.GetByIdAsync(meetingItemId);
                if (meetingItem == null)
                {
                    return NotFound($"Meeting item with ID {meetingItemId} not found");
                }

                // Check if file is large (> 100MB)
                if (model.File.Length > 100)
                {
                    _logger.LogInformation("Large file detected ({Size}MB), processing in background",
                        model.File.Length / 1024 / 1024);

                    // Start background processing
                    var uploadId = Guid.NewGuid().ToString();
                    _ = Task.Run(async () => await ProcessLargeFileUploadAsync(
                        model.File,
                        meetingItemId,
                        meetingItem,
                        userName,
                        uploadId));

                    return Accepted(new
                    {
                        message = "Large file upload started in background. You will receive an email notification when complete.",
                        uploadId = uploadId,
                        estimatedTime = "5-10 minutes"
                    });
                }

                // Normal file upload (< 100MB)
                var team = await _teamRepository.GetByIdAsync(meetingItem.RoadmapTeamId);
                if (team == null)
                {
                    return NotFound($"Roadmap team not found");
                }

                var meetingFolderPath = _fileService.CreateMeetingItemFolder(
                    team.FolderPath,
                    meetingItemId,
                    meetingItem.Title);

                var filePath = await _fileService.SaveFileAsync(model.File, meetingFolderPath, userName, meetingItemId);
                var fileSize = _fileService.GetFileSize(filePath);
                var contentType = _fileService.GetContentType(model.File.FileName);
                var fileType = _fileService.IsVideoFile(model.File.FileName) ? "Video" :
                              _fileService.IsPdfFile(model.File.FileName) ? "Document" :
                              _fileService.IsImageFile(model.File.FileName) ? "Image" : "Other";

                var meetingFile = new MeetingFile
                {
                    MeetingItemId = meetingItemId,
                    FileName = model.File.FileName,
                    FilePath = filePath,
                    FileType = fileType,
                    FileSize = fileSize,
                    MimeType = contentType,
                    UploadedBy = userName
                };

                var id = await _fileRepository.CreateAsync(meetingFile);
                meetingFile.Id = id;

                // Log upload transaction
                await _fileRepository.LogFileTransactionAsync(new FileTransactionLog
                {
                    FileId = id,
                    Action = "Upload",
                    PerformedBy = userName,
                    PerformedAt = DateTime.UtcNow,
                    IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                    UserAgent = Request.Headers["User-Agent"].ToString(),
                    AdditionalInfo = $"File size: {_fileService.GetHumanReadableFileSize(fileSize)}"
                });

                _logger.LogInformation($"File uploaded successfully. ID: {id}, Path: {filePath}");

                return CreatedAtAction(nameof(GetFileDetails), new { id }, meetingFile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error uploading file for meeting item {meetingItemId}");
                return StatusCode(500, $"An error occurred while uploading the file: {ex.Message}");
            }
        }

        /// <summary>
        /// Stream video with byte-range support (like YouTube)
        /// Supports partial content for progressive loading
        /// </summary>
        [HttpGet("StreamVideo/{id}")]
        [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status206PartialContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> StreamVideo(int id)
        {
            try
            {
                var userName = User.Identity?.Name ?? "unknown";

                var fileRecord = await _fileRepository.GetByIdAsync(id);
                if (fileRecord == null)
                {
                    return NotFound($"File with ID {id} not found");
                }

                var filePath = fileRecord.FilePath;
                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound("File not found on disk");
                }

                var fileInfo = new FileInfo(filePath);
                var contentType = _fileService.GetContentType(fileRecord.FileName);

                // Parse Range header for partial content support
                var rangeHeader = Request.Headers["Range"].ToString();
                if (!string.IsNullOrEmpty(rangeHeader))
                {
                    var range = ParseRangeHeader(rangeHeader, fileInfo.Length);
                    if (range.HasValue)
                    {
                        var (start, end) = range.Value;
                        var length = end - start + 1;

                        Response.StatusCode = 206; // Partial Content
                        Response.Headers.Add("Content-Range", $"bytes {start}-{end}/{fileInfo.Length}");
                        Response.Headers.Add("Accept-Ranges", "bytes");
                        Response.ContentLength = length;

                        var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                        stream.Seek(start, SeekOrigin.Begin);

                        // Log streaming transaction
                        await _fileRepository.LogFileTransactionAsync(new FileTransactionLog
                        {
                            FileId = id,
                            Action = "Stream",
                            PerformedBy = userName,
                            PerformedAt = DateTime.UtcNow,
                            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                            AdditionalInfo = $"Range: {start}-{end}"
                        });

                        return File(stream, contentType, enableRangeProcessing: true);
                    }
                }

                // Full file stream
                var fullStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);

                Response.Headers.Add("Accept-Ranges", "bytes");
                Response.ContentLength = fileInfo.Length;

                // Log full stream transaction
                await _fileRepository.LogFileTransactionAsync(new FileTransactionLog
                {
                    FileId = id,
                    Action = "Stream",
                    PerformedBy = userName,
                    PerformedAt = DateTime.UtcNow,
                    IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                    AdditionalInfo = "Full stream"
                });

                return File(fullStream, contentType, enableRangeProcessing: true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error streaming file {id}");
                return StatusCode(500, "An error occurred while streaming the file");
            }
        }

        /// <summary>
        /// Download file with transaction logging
        /// </summary>
        //[HttpGet("download/{id}")]
        //[ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //public async Task<IActionResult> Download(int id)
        //{
        //    try
        //    {
        //        var userName = User.Identity?.Name ?? "unknown";

        //        var fileRecord = await _fileRepository.GetByIdAsync(id);
        //        if (fileRecord == null)
        //        {
        //            return NotFound($"File with ID {id} not found");
        //        }

        //        var (fileBytes, contentType, fileName) = await _fileService.GetFileAsync(fileRecord.FilePath);

        //        // Log download transaction
        //        await _fileRepository.LogFileTransactionAsync(new FileTransactionLog
        //        {
        //            FileId = id,
        //            Action = "Download",
        //            PerformedBy = userName,
        //            PerformedAt = DateTime.UtcNow,
        //            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
        //            UserAgent = Request.Headers["User-Agent"].ToString()
        //        });

        //        return File(fileBytes, contentType, fileName);
        //    }
        //    catch (FileNotFoundException)
        //    {
        //        return NotFound("File not found on disk");
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, $"Error downloading file {id}");
        //        return StatusCode(500, "An error occurred while downloading the file");
        //    }
        //}

        /// <summary>
        /// Delete file with permission check and transaction logging
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var userName = User.Identity?.Name ?? "unknown";
                var isManager = User.IsInRole("Manager");

                var fileRecord = await _fileRepository.GetByIdAsync(id);
                if (fileRecord == null)
                {
                    return NotFound($"File with ID {id} not found");
                }

                // Permission check: only file owner or manager can delete
                if (fileRecord.UploadedBy.ToLower() != userName.ToLower() && !isManager)
                {
                    return Forbid("You don't have permission to delete this file");
                }

                // Delete physical file
                await _fileService.DeleteFileAsync(fileRecord.FilePath);

                // Delete database record
                var deleted = await _fileRepository.DeleteAsync(id);
                if (!deleted)
                {
                    return StatusCode(500, "Failed to delete file record");
                }

                // Log delete transaction
                await _fileRepository.LogFileTransactionAsync(new FileTransactionLog
                {
                    FileId = id,
                    Action = "Delete",
                    PerformedBy = userName,
                    PerformedAt = DateTime.UtcNow,
                    IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
                    AdditionalInfo = $"File: {fileRecord.FileName}"
                });

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting file {id}");
                return StatusCode(500, "An error occurred while deleting the file");
            }
        }

        /// <summary>
        /// Bulk delete files with permission validation
        /// </summary>
        [HttpPost("bulk-delete")]
        [ProducesResponseType(typeof(BulkFileOperationResult), StatusCodes.Status200OK)]
        public async Task<ActionResult<BulkFileOperationResult>> BulkDelete([FromBody] BulkFileOperationRequest request)
        {
            try
            {
                var userName = User.Identity?.Name ?? "unknown";
                request.PerformedBy = userName;

                var result = await _fileRepository.BulkDeleteFilesAsync(request.FileIds, userName);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in bulk delete operation");
                return StatusCode(500, "An error occurred during bulk delete");
            }
        }

        /// <summary>
        /// Get file transaction logs (audit trail)
        /// </summary>
        [HttpGet("{id}/transactions")]
        [ProducesResponseType(typeof(List<FileTransactionLog>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<FileTransactionLog>>> GetTransactionLogs(
            int id,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 50)
        {
            try
            {
                var logs = await _fileRepository.GetFileTransactionLogsAsync(id, pageNumber, pageSize);
                return Ok(logs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving transaction logs for file {id}");
                return StatusCode(500, "An error occurred while retrieving transaction logs");
            }
        }

        /// <summary>
        /// Get all transaction logs with pagination
        /// </summary>
        [HttpGet("transactions/all")]
        [Authorize(Roles = "Manager,Admin")]
        [ProducesResponseType(typeof(List<FileTransactionLog>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<FileTransactionLog>>> GetAllTransactionLogs(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 100)
        {
            try
            {
                var logs = await _fileRepository.GetFileTransactionLogsAsync(null, pageNumber, pageSize);
                return Ok(logs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all transaction logs");
                return StatusCode(500, "An error occurred while retrieving transaction logs");
            }
        }

        // Private helper methods

        private async Task ProcessLargeFileUploadAsync(
            IFormFile file,
            int meetingItemId,
            MeetingItem meetingItem,
            string userName,
            string uploadId)
        {
            try
            {
                _logger.LogInformation("Starting large file upload processing: {UploadId}", uploadId);

                var team = await _teamRepository.GetByIdAsync(meetingItem.RoadmapTeamId);
                if (team == null)
                {
                    _logger.LogError("Team not found for meeting item {MeetingItemId}", meetingItemId);
                    return;
                }

                var meetingFolderPath = _fileService.CreateMeetingItemFolder(
                    team.FolderPath,
                    meetingItemId,
                    meetingItem.Title);

                var filePath = await _fileService.SaveFileAsync(file, meetingFolderPath, userName, meetingItemId);
                var fileSize = _fileService.GetFileSize(filePath);
                var contentType = _fileService.GetContentType(file.FileName);
                var fileType = _fileService.IsVideoFile(file.FileName) ? "Video" :
                              _fileService.IsPdfFile(file.FileName) ? "Document" :
                              _fileService.IsImageFile(file.FileName) ? "Image" : "Other";

                var meetingFile = new MeetingFile
                {
                    MeetingItemId = meetingItemId,
                    FileName = file.FileName,
                    FilePath = filePath,
                    FileType = fileType,
                    FileSize = fileSize,
                    MimeType = contentType,
                    UploadedBy = userName
                };

                var id = await _fileRepository.CreateAsync(meetingFile);

                // Log upload transaction
                await _fileRepository.LogFileTransactionAsync(new FileTransactionLog
                {
                    FileId = id,
                    Action = "Large Upload Complete",
                    PerformedBy = userName,
                    PerformedAt = DateTime.UtcNow,
                    AdditionalInfo = $"Upload ID: {uploadId}, Size: {_fileService.GetHumanReadableFileSize(fileSize)}"
                });

                // TODO: Send email notification
                // await _emailService.SendUploadCompleteEmail(userEmail, file.FileName, uploadId);

                _logger.LogInformation("Large file upload completed: {UploadId}, FileId: {FileId}", uploadId, id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing large file upload: {UploadId}", uploadId);
                // TODO: Send email notification about failure
            }
        }

        private (long start, long end)? ParseRangeHeader(string rangeHeader, long fileLength)
        {
            try
            {
                if (string.IsNullOrEmpty(rangeHeader) || !rangeHeader.StartsWith("bytes="))
                    return null;

                var range = rangeHeader.Substring(6).Split('-');
                var start = string.IsNullOrEmpty(range[0]) ? 0 : long.Parse(range[0]);
                var end = string.IsNullOrEmpty(range[1]) ? fileLength - 1 : long.Parse(range[1]);

                if (start > end || start < 0 || end >= fileLength)
                    return null;

                return (start, end);
            }
            catch
            {
                return null;
            }
        }
    }
}