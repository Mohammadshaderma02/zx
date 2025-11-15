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
