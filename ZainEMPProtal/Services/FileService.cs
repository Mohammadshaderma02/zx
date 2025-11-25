using ZainEMPProtal.Models.KickOffMeeting;

namespace ZainEMPProtal.Services
{
    public interface IFileService
    {
        Task<string> SaveFileAsync(IFormFile file, string folderPath, string uploadedBy, int? meetingItemId);
        Task<bool> DeleteFileAsync(string filePath);
        Task<(byte[] fileBytes, string contentType, string fileName)> GetFileAsync(string filePath);
        bool IsVideoFile(string fileName);
        bool IsPdfFile(string fileName);
        bool IsImageFile(string fileName);
        string GetContentType(string fileName);
        long GetFileSize(string filePath);
        string CreateMeetingItemFolder(string teamFolderPath, int? meetingItemId, string meetingTitle);
        VideoMetadata? GetVideoMetadata(string filePath);
        Task<byte[]?> GetVideoThumbnailAsync(string filePath);
        bool ValidateFileType(string fileName, string[] allowedTypes);
        string GetHumanReadableFileSize(long bytes);
    }

    public class FileService : IFileService
    {
        private readonly ILogger<FileService> _logger;
        private readonly string _baseNetworkPath = @"\\192.168.217.22\users\IT\Common\QA Testing Items Meeting";
        private const long MaxFileSize = 524288000; // 500MB

        public FileService(ILogger<FileService> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Creates a folder structure for a meeting item with subfolders
        /// Example: \\192.168.217.22\users\IT\Common\QA Testing Items Meeting\Engineering\Meeting_123_KickoffDemo
        /// </summary>
        public string CreateMeetingItemFolder(string teamFolderPath, int? meetingItemId, string meetingTitle)
        {
            try
            {
                // Sanitize the meeting title to be file system safe
                var safeMeetingTitle = SanitizeFileName(meetingTitle);

                // Create a unique folder name with meeting ID and title
                var folderName = $"Meeting_{meetingItemId}_{safeMeetingTitle}";
                var meetingFolderPath = Path.Combine(teamFolderPath, folderName);

                // Create the directory if it doesn't exist
                if (!Directory.Exists(meetingFolderPath))
                {
                    Directory.CreateDirectory(meetingFolderPath);
                    _logger.LogInformation($"Created meeting folder: {meetingFolderPath}");
                }

                // Create subfolders for organization
                var subFolders = new[] { "Videos", "Documents", "Images", "Others" };
                foreach (var subFolder in subFolders)
                {
                    var subFolderPath = Path.Combine(meetingFolderPath, subFolder);
                    if (!Directory.Exists(subFolderPath))
                    {
                        Directory.CreateDirectory(subFolderPath);
                        _logger.LogInformation($"Created subfolder: {subFolderPath}");
                    }
                }

                return meetingFolderPath;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error creating meeting folder for item {meetingItemId}");
                throw;
            }
        }

        /// <summary>
        /// Saves a file to the network path with proper folder structure
        /// </summary>
        /// 
        public async Task<string> SaveFileAsync(
            IFormFile file,
            string folderPath,
            string uploadedBy,
            int? meetingItemId)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty", nameof(file));

            // Cache all file properties immediately
            var originalFileName = file.FileName;
            var fileLength = file.Length;

            if (string.IsNullOrWhiteSpace(originalFileName))
                throw new ArgumentException("Filename is required", nameof(file));

            if (string.IsNullOrWhiteSpace(folderPath))
                throw new ArgumentException("Folder path is required", nameof(folderPath));

            if (string.IsNullOrWhiteSpace(uploadedBy))
                throw new ArgumentException("UploadedBy is required", nameof(uploadedBy));

            try
            {
                // Use cached fileLength instead of file.Length
                if (fileLength > MaxFileSize)
                {
                    var maxSize = GetHumanReadableFileSize(MaxFileSize);
                    throw new ArgumentException($"File size exceeds maximum allowed size of {maxSize}", nameof(file));
                }

                // Ensure root folder exists
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                    _logger.LogInformation("Folder created successfully: {FolderPath}", folderPath);
                }

                // Use cached originalFileName
                string subFolder;
                if (IsVideoFile(originalFileName))
                {
                    subFolder = Path.Combine(folderPath, "Videos");
                }
                else if (IsPdfFile(originalFileName))
                {
                    subFolder = Path.Combine(folderPath, "Documents");
                }
                else if (IsImageFile(originalFileName))
                {
                    subFolder = Path.Combine(folderPath, "Images");
                }
                else
                {
                    subFolder = Path.Combine(folderPath, "Others");
                }

                if (!Directory.Exists(subFolder))
                {
                    Directory.CreateDirectory(subFolder);
                }

                // Use cached originalFileName
                var fileExtension = Path.GetExtension(originalFileName);
                var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(originalFileName);
                var sanitizedFileName = SanitizeFileName(fileNameWithoutExtension);
                var uniqueFileName = $"{sanitizedFileName}_{DateTime.Now:yyyyMMddHHmmss}{fileExtension}";
                var filePath = Path.Combine(subFolder, uniqueFileName);

                // Open and copy the stream immediately
                using (var stream = new FileStream(
                    filePath,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.None,
                    bufferSize: 4096,
                    useAsync: true))
                {
                    await file.CopyToAsync(stream);
                }

                _logger.LogInformation("File saved successfully: {FilePath}", filePath);
                return filePath;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving file");
                throw;
            }
        }
        //public async Task<string> SaveFileAsync(IFormFile file, string folderPath, string uploadedBy, int? meetingItemId)
        //{
        //    try
        //    {
        //        if (file == null || file.Length == 0)
        //            throw new ArgumentException("File is empty");

        //        // Validate file size
        //        if (file.Length > MaxFileSize)
        //            throw new ArgumentException($"File size exceeds maximum allowed size of {GetHumanReadableFileSize(MaxFileSize)}");

        //        // Check if network path is accessible
        //        if (!Directory.Exists(folderPath))
        //        {
        //            _logger.LogWarning($"Folder does not exist, attempting to create: {folderPath}");

        //            try
        //            {
        //                Directory.CreateDirectory(folderPath);
        //                _logger.LogInformation($"Folder created successfully: {folderPath}");
        //            }
        //            catch (Exception ex)
        //            {
        //                _logger.LogError(ex, $"Failed to create folder: {folderPath}");
        //                throw new IOException($"Cannot access or create network folder: {folderPath}", ex);
        //            }
        //        }

        //        // Determine subfolder based on file type
        //        string subFolder;
        //        if (IsVideoFile(file.FileName))
        //        {
        //            subFolder = Path.Combine(folderPath, "Videos");
        //        }
        //        else if (IsPdfFile(file.FileName))
        //        {
        //            subFolder = Path.Combine(folderPath, "Documents");
        //        }
        //        else if (IsImageFile(file.FileName))
        //        {
        //            subFolder = Path.Combine(folderPath, "Images");
        //        }
        //        else
        //        {
        //            subFolder = Path.Combine(folderPath, "Others");
        //        }

        //        // Create subfolder if it doesn't exist
        //        if (!Directory.Exists(subFolder))
        //        {
        //            Directory.CreateDirectory(subFolder);
        //            _logger.LogInformation($"Created subfolder: {subFolder}");
        //        }

        //        // Generate unique filename
        //        var fileExtension = Path.GetExtension(file.FileName);
        //        var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(file.FileName);
        //        var sanitizedFileName = SanitizeFileName(fileNameWithoutExtension);
        //        var uniqueFileName = $"{sanitizedFileName}_{DateTime.Now:yyyyMMddHHmmss}{fileExtension}";
        //        var filePath = Path.Combine(subFolder, uniqueFileName);

        //        _logger.LogInformation($"Attempting to save file to: {filePath} (Size: {file.Length} bytes)");

        //        // Save file with retry logic
        //        int retryCount = 3;
        //        for (int i = 0; i < retryCount; i++)
        //        {
        //            try
        //            {
        //                using (var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
        //                {
        //                    await file.CopyToAsync(stream);
        //                    await stream.FlushAsync();
        //                }

        //                // Verify file was saved
        //                if (System.IO.File.Exists(filePath))
        //                {
        //                    var fileInfo = new FileInfo(filePath);
        //                    _logger.LogInformation($"File saved successfully: {filePath} (Size: {fileInfo.Length} bytes) by {uploadedBy}");
        //                    return filePath;
        //                }
        //            }
        //            catch (IOException ex) when (i < retryCount - 1)
        //            {
        //                _logger.LogWarning($"Retry {i + 1}/{retryCount} - Error saving file: {ex.Message}");
        //                await Task.Delay(1000); // Wait 1 second before retry
        //            }
        //        }

        //        throw new IOException($"File was not saved successfully after {retryCount} attempts: {filePath}");
        //    }
        //    catch (UnauthorizedAccessException ex)
        //    {
        //        _logger.LogError(ex, $"Access denied to folder: {folderPath}");
        //        throw new IOException($"Access denied to network folder. Check permissions for: {folderPath}", ex);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error saving file");
        //        throw;
        //    }
        //}

        public async Task<bool> DeleteFileAsync(string filePath)
        {
            try
            {
                if (System.IO.File.Exists(filePath))
                {
                    await Task.Run(() => System.IO.File.Delete(filePath));
                    _logger.LogInformation($"File deleted: {filePath}");

                    // Try to delete empty parent folders
                    CleanupEmptyFolders(filePath);

                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting file: {filePath}");
                throw;
            }
        }

        public async Task<(byte[] fileBytes, string contentType, string fileName)> GetFileAsync(string filePath)
        {
            try
            {
                if (!System.IO.File.Exists(filePath))
                    throw new FileNotFoundException("File not found", filePath);

                var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
                var fileName = Path.GetFileName(filePath);
                var contentType = GetContentType(fileName);

                return (fileBytes, contentType, fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error reading file: {filePath}");
                throw;
            }
        }

        public bool IsVideoFile(string fileName)
        {
            var videoExtensions = new[] { ".mp4", ".avi", ".mov", ".wmv", ".flv", ".mkv", ".webm", ".m4v", ".mpg", ".mpeg" };
            var extension = Path.GetExtension(fileName)?.ToLowerInvariant();
            return videoExtensions.Contains(extension);
        }

        public bool IsPdfFile(string fileName)
        {
            var extension = Path.GetExtension(fileName)?.ToLowerInvariant();
            return extension == ".pdf";
        }

        public bool IsImageFile(string fileName)
        {
            var imageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".svg", ".webp" };
            var extension = Path.GetExtension(fileName)?.ToLowerInvariant();
            return imageExtensions.Contains(extension);
        }

        public string GetContentType(string fileName)
        {
            var extension = Path.GetExtension(fileName)?.ToLowerInvariant();
            return extension switch
            {
                ".mp4" => "video/mp4",
                ".avi" => "video/x-msvideo",
                ".mov" => "video/quicktime",
                ".wmv" => "video/x-ms-wmv",
                ".flv" => "video/x-flv",
                ".mkv" => "video/x-matroska",
                ".webm" => "video/webm",
                ".m4v" => "video/x-m4v",
                ".mpg" => "video/mpeg",
                ".mpeg" => "video/mpeg",
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".ppt" => "application/vnd.ms-powerpoint",
                ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".svg" => "image/svg+xml",
                ".webp" => "image/webp",
                ".txt" => "text/plain",
                ".csv" => "text/csv",
                ".zip" => "application/zip",
                ".rar" => "application/x-rar-compressed",
                _ => "application/octet-stream"
            };
        }

        public long GetFileSize(string filePath)
        {
            if (System.IO.File.Exists(filePath))
            {
                return new FileInfo(filePath).Length;
            }
            return 0;
        }

        /// <summary>
        /// Get video metadata information
        /// </summary>
        public VideoMetadata? GetVideoMetadata(string filePath)
        {
            try
            {
                if (!System.IO.File.Exists(filePath))
                    return null;

                var fileInfo = new FileInfo(filePath);

                return new VideoMetadata
                {
                    FileName = fileInfo.Name,
                    FileSize = fileInfo.Length,
                    FileSizeFormatted = GetHumanReadableFileSize(fileInfo.Length),
                    Duration = null, // Would need FFmpeg or similar to get actual duration
                    Resolution = null,
                    Format = Path.GetExtension(filePath).TrimStart('.').ToUpperInvariant(),
                    CreatedDate = fileInfo.CreationTime,
                    ModifiedDate = fileInfo.LastWriteTime
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting video metadata for: {filePath}");
                return null;
            }
        }

        /// <summary>
        /// Get video thumbnail (placeholder for future implementation)
        /// </summary>
        public async Task<byte[]?> GetVideoThumbnailAsync(string filePath)
        {
            // Placeholder for future video thumbnail generation
            // Can be implemented using FFmpeg or similar libraries
            return await Task.FromResult<byte[]?>(null);
        }

        /// <summary>
        /// Validate file type against allowed types
        /// </summary>
        public bool ValidateFileType(string fileName, string[] allowedTypes)
        {
            var extension = Path.GetExtension(fileName)?.ToLowerInvariant();
            return allowedTypes.Contains(extension);
        }

        /// <summary>
        /// Convert bytes to human-readable file size
        /// </summary>
        public string GetHumanReadableFileSize(long bytes)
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

        private string SanitizeFileName(string fileName)
        {
            // Remove invalid characters from filename
            var invalidChars = Path.GetInvalidFileNameChars();
            var sanitized = new string(fileName
                .Where(c => !invalidChars.Contains(c))
                .ToArray());

            // Replace spaces with underscores
            sanitized = sanitized.Replace(" ", "_");

            // Limit length
            if (sanitized.Length > 50)
            {
                sanitized = sanitized.Substring(0, 50);
            }

            return sanitized;
        }

        private void CleanupEmptyFolders(string filePath)
        {
            try
            {
                var directory = Path.GetDirectoryName(filePath);
                if (string.IsNullOrEmpty(directory))
                    return;

                // Don't delete if it's a team root folder
                if (directory.Equals(_baseNetworkPath, StringComparison.OrdinalIgnoreCase))
                    return;

                // Check if directory is empty
                if (Directory.Exists(directory) && !Directory.EnumerateFileSystemEntries(directory).Any())
                {
                    Directory.Delete(directory);
                    _logger.LogInformation($"Deleted empty folder: {directory}");

                    // Recursively check parent folder
                    CleanupEmptyFolders(directory);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, $"Could not cleanup empty folders for: {filePath}");
            }
        }
    }
}