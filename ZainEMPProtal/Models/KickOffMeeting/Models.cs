using System.ComponentModel.DataAnnotations;

namespace ZainEMPProtal.Models.KickOffMeeting
{
    public class CreateMeetingItemDTO
    {
        public int RoadmapTeamId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime? MeetingDate { get; set; }
        public string? QATestingPerson { get; set; }
        public string UploadedBy { get; set; } = string.Empty;
    }

    public class UpdateMeetingItemDTO
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime? MeetingDate { get; set; }
        public int Status { get; set; }
        public string? QATestingPerson { get; set; }
        public string LastModifiedBy { get; set; } = string.Empty;
    }
    public class FileUploadRequest
    {
        public IFormFile File { get; set; } = null!;
        public string UploadedBy { get; set; } = string.Empty;
    }
    public class VideoMetadata
    {
        public string FileName { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string FileSizeFormatted { get; set; } = string.Empty;
        public TimeSpan? Duration { get; set; }
        public string? Resolution { get; set; }
        public string Format { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
    }
    public class MeetingFileUploadRequest
    {
        public IFormFile File { get; set; } = null!;
        public string UploadedBy { get; set; } = string.Empty;
    }
    // <summary>
    /// Enhanced file search and filter request
    /// </summary>
    public class FileSearchRequest
    {
        public int? TeamId { get; set; }
        public int? MeetingItemId { get; set; }
        public string? FileName { get; set; }
        public string? FileType { get; set; } // Video, Document, Image, Other
        public string? UploadedBy { get; set; }
        public DateTime? UploadedFrom { get; set; }
        public DateTime? UploadedTo { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "UploadedDate"; // UploadedDate, FileName, FileSize
        public string SortDirection { get; set; } = "desc"; // asc, desc
    }

    /// <summary>
    /// Paginated file result
    /// </summary>
    public class PaginatedFileResult
    {
        public List<MeetingFileDto> Files { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }

    /// <summary>
    /// File DTO with additional metadata
    /// </summary>
    public class MeetingFileDto
    {
        public int Id { get; set; }
        public int? MeetingItemId { get; set; }
        public string MeetingItemTitle { get; set; } = string.Empty;
        public int RoadmapTeamId { get; set; }
        public string RoadmapTeamName { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public long? FileSize { get; set; }
        public string FileSizeFormatted { get; set; } = string.Empty;
        public string MimeType { get; set; } = string.Empty;
        public string UploadedBy { get; set; } = string.Empty;
        public string UploadedByName { get; set; } = string.Empty;
        public DateTime UploadedDate { get; set; }
        public string StreamUrl { get; set; } = string.Empty;
        public string DownloadUrl { get; set; } = string.Empty;
        public bool CanDelete { get; set; }
        public bool CanEdit { get; set; }
    }

    /// <summary>
    /// Large file upload request with background processing
    /// </summary>
    public class LargeFileUploadRequest
    {
        [Required]
        public IFormFile File { get; set; } = null!;

        [Required]
        public int MeetingItemId { get; set; }

        [Required]
        [EmailAddress]
        public string UploaderEmail { get; set; } = string.Empty;

        [Required]
        public string UploadedBy { get; set; } = string.Empty;

        public string? Description { get; set; }
    }

    /// <summary>
    /// Upload progress tracking
    /// </summary>
    public class FileUploadProgress
    {
        public string UploadId { get; set; } = Guid.NewGuid().ToString();
        public string FileName { get; set; } = string.Empty;
        public long TotalBytes { get; set; }
        public long UploadedBytes { get; set; }
        public int ProgressPercentage => TotalBytes > 0 ? (int)((UploadedBytes * 100) / TotalBytes) : 0;
        public UploadStatus Status { get; set; }
        public string? ErrorMessage { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? CompletedTime { get; set; }
        public int? FileId { get; set; }
    }

    public enum UploadStatus
    {
        Pending,
        Uploading,
        Processing,
        Completed,
        Failed
    }

    /// <summary>
    /// Video streaming range request
    /// </summary>
    public class VideoStreamRequest
    {
        public int FileId { get; set; }
        public long? StartByte { get; set; }
        public long? EndByte { get; set; }
        public string Quality { get; set; } = "auto"; // auto, 360p, 480p, 720p, 1080p
    }

    /// <summary>
    /// File transaction log for audit trail
    /// </summary>
    public class FileTransactionLog
    {
        public int Id { get; set; }
        public int FileId { get; set; }
        public string Action { get; set; } = string.Empty; // Upload, Download, Delete, View
        public string PerformedBy { get; set; } = string.Empty;
        public DateTime PerformedAt { get; set; }
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public string? AdditionalInfo { get; set; }
    }

    /// <summary>
    /// File statistics for dashboard
    /// </summary>
    public class FileStatistics
    {
        public int TotalFiles { get; set; }
        public int VideoFiles { get; set; }
        public int DocumentFiles { get; set; }
        public int ImageFiles { get; set; }
        public int OtherFiles { get; set; }
        public long TotalStorageUsed { get; set; }
        public string TotalStorageFormatted { get; set; } = string.Empty;
        public int FilesUploadedToday { get; set; }
        public int FilesUploadedThisWeek { get; set; }
        public int FilesUploadedThisMonth { get; set; }
        public List<TopUploader> TopUploaders { get; set; } = new();
        public List<TeamFileCount> FilesByTeam { get; set; } = new();
    }

    public class TopUploader
    {
        public string UploadedBy { get; set; } = string.Empty;
        public string UploaderName { get; set; } = string.Empty;
        public int FileCount { get; set; }
        public long TotalSize { get; set; }
        public string TotalSizeFormatted { get; set; } = string.Empty;
    }

    public class TeamFileCount
    {
        public int TeamId { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public int FileCount { get; set; }
        public long TotalSize { get; set; }
        public string TotalSizeFormatted { get; set; } = string.Empty;
    }

    /// <summary>
    /// Bulk file operations
    /// </summary>
    public class BulkFileOperationRequest
    {
        [Required]
        public List<int> FileIds { get; set; } = new();

        [Required]
        public string Operation { get; set; } = string.Empty; // Delete, Move, ChangeTeam

        public int? TargetMeetingItemId { get; set; }
        public string? PerformedBy { get; set; }
    }

    public class BulkFileOperationResult
    {
        public int SuccessCount { get; set; }
        public int FailureCount { get; set; }
        public List<string> Errors { get; set; } = new();
        public string Message { get; set; } = string.Empty;
    }
    public class MeetingFile
    {
        public int Id { get; set; }
        public int? MeetingItemId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string? FileType { get; set; }
        public long? FileSize { get; set; }
        public string? MimeType { get; set; }
        public string UploadedBy { get; set; } = string.Empty;
        public DateTime UploadedDate { get; set; }
    }
    public class RoadmapTeam
    {
        public int Id { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string FolderPath { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
    }
    public class MeetingItem
    {
        public int Id { get; set; }
        public int RoadmapTeamId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime? MeetingDate { get; set; }
        public int Status { get; set; }=0;
        public string UploadedBy { get; set; } = string.Empty;
        public DateTime UploadedDate { get; set; }
        public string? QATestingPerson { get; set; }
        public string? LastModifiedBy { get; set; }
        public DateTime? LastModifiedDate { get; set; }

        // Navigation
        public string? RoadmapTeamName { get; set; }
        public List<MeetingFile> Files { get; set; } = new();
    }
}
