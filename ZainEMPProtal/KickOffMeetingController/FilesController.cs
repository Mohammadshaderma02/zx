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
        [HttpPost("upload/{meetingItemId}")]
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
        [HttpGet("stream/{id}")]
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

        /// <summary>
        /// Delete a file (removes from disk and database)
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var fileRecord = await _fileRepository.GetByIdAsync(id);
                if (fileRecord == null)
                {
                    return NotFound($"File with ID {id} not found");
                }

                // Delete physical file
                await _fileService.DeleteFileAsync(fileRecord.FilePath);

                // Delete database record
                var deleted = await _fileRepository.DeleteAsync(id);
                if (!deleted)
                {
                    return StatusCode(500, "Failed to delete file record");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting file {id}");
                return StatusCode(500, "An error occurred while deleting the file");
            }
        }
    }
}