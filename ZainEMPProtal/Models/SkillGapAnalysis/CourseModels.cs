using System.ComponentModel.DataAnnotations;

namespace ZainEMPProtal.Models.SkillGapAnalysis
{
    /// <summary>
    /// Course statistics model
    /// </summary>
    public class CourseStatistics
    {
        public int TotalCourses { get; set; }
        public int TotalDepartments { get; set; }
        public int TotalAreas { get; set; }
        public int TotalSkills { get; set; }
        public int TotalLevels { get; set; }
        public List<string> Departments { get; set; } = new();
        public List<string> Areas { get; set; } = new();
        public List<string> Skills { get; set; } = new();
        public List<string> Levels { get; set; } = new();
    }

    /// <summary>
    /// Enhanced bulk import result model with detailed statistics
    /// </summary>
    public class BulkImportResult
    {
        public int TotalProcessed { get; set; }
        public int SuccessCount { get; set; }
        public int FailureCount { get; set; }
        public int SkippedCount { get; set; }
        public List<string> Errors { get; set; } = new();
        public List<string> Warnings { get; set; } = new();
        public List<Course> ImportedCourses { get; set; } = new();
        public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
        public string? FileName { get; set; }
        public long FileSizeBytes { get; set; }
        public TimeSpan ProcessingTime { get; set; }

        /// <summary>
        /// Success percentage (0-100)
        /// </summary>
        public double SuccessRate => TotalProcessed > 0 ? Math.Round((double)SuccessCount / TotalProcessed * 100, 2) : 0;

        /// <summary>
        /// Failure percentage (0-100)
        /// </summary>
        public double FailureRate => TotalProcessed > 0 ? Math.Round((double)FailureCount / TotalProcessed * 100, 2) : 0;

        /// <summary>
        /// File size in human readable format
        /// </summary>
        public string FileSizeFormatted
        {
            get
            {
                if (FileSizeBytes < 1024) return $"{FileSizeBytes} bytes";
                if (FileSizeBytes < 1024 * 1024) return $"{FileSizeBytes / 1024.0:F1} KB";
                return $"{FileSizeBytes / (1024.0 * 1024.0):F1} MB";
            }
        }

        /// <summary>
        /// Processing time in human readable format
        /// </summary>
        public string ProcessingTimeFormatted
        {
            get
            {
                if (ProcessingTime.TotalSeconds < 1) return $"{ProcessingTime.TotalMilliseconds:F0} ms";
                if (ProcessingTime.TotalMinutes < 1) return $"{ProcessingTime.TotalSeconds:F1} seconds";
                return $"{ProcessingTime.TotalMinutes:F1} minutes";
            }
        }

        /// <summary>
        /// Summary message
        /// </summary>
        public string Summary => $"Processed {TotalProcessed} records: {SuccessCount} succeeded, {FailureCount} failed, {SkippedCount} skipped";

        /// <summary>
        /// Detailed summary with percentages
        /// </summary>
        public string DetailedSummary => $"{Summary} | Success Rate: {SuccessRate}% | Processing Time: {ProcessingTimeFormatted}";

        /// <summary>
        /// Indicates if the import had any successes
        /// </summary>
        public bool HasSuccesses => SuccessCount > 0;

        /// <summary>
        /// Indicates if the import had any failures
        /// </summary>
        public bool HasFailures => FailureCount > 0;

        /// <summary>
        /// Indicates if the import had any warnings
        /// </summary>
        public bool HasWarnings => Warnings.Any();

        /// <summary>
        /// Indicates if this was a complete success (no failures or warnings)
        /// </summary>
        public bool IsCompleteSuccess => HasSuccesses && !HasFailures && !HasWarnings;

        /// <summary>
        /// Indicates if this was a partial success (some successes, some failures)
        /// </summary>
        public bool IsPartialSuccess => HasSuccesses && HasFailures;
    }

    /// <summary>
    /// Enhanced course validation result model with detailed feedback
    /// </summary>
    public class CourseValidationResult
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; } = new();
        public List<string> Warnings { get; set; } = new();
        public List<string> InfoMessages { get; set; } = new();

        /// <summary>
        /// Indicates if there are any issues (errors or warnings)
        /// </summary>
        public bool HasIssues => Errors.Any() || Warnings.Any();

        /// <summary>
        /// Total number of issues
        /// </summary>
        public int IssueCount => Errors.Count + Warnings.Count;

        /// <summary>
        /// Summary of validation result
        /// </summary>
        public string Summary
        {
            get
            {
                if (IsValid && !HasIssues) return "Valid";
                if (IsValid && Warnings.Any()) return $"Valid with {Warnings.Count} warning(s)";
                return $"Invalid - {Errors.Count} error(s), {Warnings.Count} warning(s)";
            }
        }
    }

    /// <summary>
    /// Course export request model
    /// </summary>
    public class CourseExportRequest
    {
        public CourseSearchRequest SearchCriteria { get; set; } = new();
        public string Format { get; set; } = "csv"; // csv, excel
        public bool IncludeHeaders { get; set; } = true;
        public List<string> ColumnsToInclude { get; set; } = new();
    }

    /// <summary>
    /// File upload request wrapper model (optional - for complex scenarios)
    /// </summary>
    public class FileUploadRequest
    {
        [Required(ErrorMessage = "File is required")]
        public IFormFile File { get; set; } = null!;

        public string? Description { get; set; }

        /// <summary>
        /// If true, only validates the file without importing
        /// </summary>
        public bool ValidateOnly { get; set; } = false;

        /// <summary>
        /// Skip rows with validation warnings (import only valid rows)
        /// </summary>
        public bool SkipWarnings { get; set; } = false;

        /// <summary>
        /// Maximum number of errors to report (0 = unlimited)
        /// </summary>
        public int MaxErrorsToReport { get; set; } = 100;
    }

    /// <summary>
    /// Import preview result model (for validation-only requests)
    /// </summary>
    public class ImportPreviewResult
    {
        public int TotalRows { get; set; }
        public int ValidRows { get; set; }
        public int InvalidRows { get; set; }
        public int RowsWithWarnings { get; set; }
        public List<string> Errors { get; set; } = new();
        public List<string> Warnings { get; set; } = new();
        public List<Course> SampleValidCourses { get; set; } = new(); // First 5 valid courses as preview
        public List<string> DetectedDepartments { get; set; } = new();
        public List<string> DetectedAreas { get; set; } = new();
        public List<string> DetectedSkills { get; set; } = new();

        /// <summary>
        /// Validation rate percentage
        /// </summary>
        public double ValidationRate => TotalRows > 0 ? Math.Round((double)ValidRows / TotalRows * 100, 2) : 0;

        /// <summary>
        /// Summary of preview results
        /// </summary>
        public string Summary => $"Preview: {ValidRows}/{TotalRows} valid rows ({ValidationRate}%)";
    }

    /// <summary>
    /// Create course request model
    /// </summary>
    public class CreateCourseRequest
    {
        [Required(ErrorMessage = "Course number is required")]
        [StringLength(50, ErrorMessage = "Course number cannot exceed 50 characters")]
        public string CourseNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Main department is required")]
        [StringLength(100, ErrorMessage = "Main department cannot exceed 100 characters")]
        public string MainDepartment { get; set; } = string.Empty;

        [Required(ErrorMessage = "Area is required")]
        [StringLength(100, ErrorMessage = "Area cannot exceed 100 characters")]
        public string Area { get; set; } = string.Empty;

        [Required(ErrorMessage = "Skill is required")]
        [StringLength(100, ErrorMessage = "Skill cannot exceed 100 characters")]
        public string Skill { get; set; } = string.Empty;

        [Required(ErrorMessage = "Course name is required")]
        [StringLength(200, ErrorMessage = "Course name cannot exceed 200 characters")]
        public string CourseName { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Level cannot exceed 50 characters")]
        public string Level { get; set; } = string.Empty;

        [Url(ErrorMessage = "Please enter a valid URL")]
        [StringLength(500, ErrorMessage = "Link cannot exceed 500 characters")]
        public string Link { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Course division cannot exceed 100 characters")]
        public string CourseDivision { get; set; } = string.Empty;
    }

    /// <summary>
    /// Update course request model
    /// </summary>
    public class UpdateCourseRequest
    {
        [Required(ErrorMessage = "Course ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Course ID must be greater than 0")]
        public int ID { get; set; }

        [Required(ErrorMessage = "Course number is required")]
        [StringLength(50, ErrorMessage = "Course number cannot exceed 50 characters")]
        public string CourseNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Main department is required")]
        [StringLength(100, ErrorMessage = "Main department cannot exceed 100 characters")]
        public string MainDepartment { get; set; } = string.Empty;

        [Required(ErrorMessage = "Area is required")]
        [StringLength(100, ErrorMessage = "Area cannot exceed 100 characters")]
        public string Area { get; set; } = string.Empty;

        [Required(ErrorMessage = "Skill is required")]
        [StringLength(100, ErrorMessage = "Skill cannot exceed 100 characters")]
        public string Skill { get; set; } = string.Empty;

        [Required(ErrorMessage = "Course name is required")]
        [StringLength(200, ErrorMessage = "Course name cannot exceed 200 characters")]
        public string CourseName { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Level cannot exceed 50 characters")]
        public string Level { get; set; } = string.Empty;

        [Url(ErrorMessage = "Please enter a valid URL")]
        [StringLength(500, ErrorMessage = "Link cannot exceed 500 characters")]
        public string Link { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Course division cannot exceed 100 characters")]
        public string CourseDivision { get; set; } = string.Empty;
    }

    /// <summary>
    /// Course search/filter request model
    /// </summary>
    public class CourseSearchRequest
    {
        public string? CourseNo { get; set; }
        public string? MainDepartment { get; set; }
        public string? Area { get; set; }
        public string? Skill { get; set; }
        public string? CourseName { get; set; }
        public string? Level { get; set; }
        public string? CourseDivision { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        /// <summary>
        /// Sort field (CourseNo, CourseName, MainDepartment, etc.)
        /// </summary>
        public string? SortBy { get; set; }

        /// <summary>
        /// Sort direction (asc, desc)
        /// </summary>
        public string SortDirection { get; set; } = "asc";
    }

    /// <summary>
    /// Paginated course result model
    /// </summary>
    public class PaginatedCourseResult
    {
        public List<Course> Courses { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;

        /// <summary>
        /// Range of items being displayed (e.g., "1-10 of 100")
        /// </summary>
        public string DisplayRange
        {
            get
            {
                if (TotalCount == 0) return "0 items";
                var start = (PageNumber - 1) * PageSize + 1;
                var end = Math.Min(PageNumber * PageSize, TotalCount);
                return $"{start}-{end} of {TotalCount} items";
            }
        }
    }

    /// <summary>
    /// CSV template metadata for download
    /// </summary>
    public class CsvTemplateInfo
    {
        public string FileName { get; set; } = "Course_Upload_Template.csv";
        public string ContentType { get; set; } = "text/csv";
        public List<CsvFieldInfo> Fields { get; set; } = new();
        public List<string> SampleRows { get; set; } = new();
        public string Instructions { get; set; } = string.Empty;
    }

    /// <summary>
    /// CSV field information for template documentation
    /// </summary>
    public class CsvFieldInfo
    {
        public string FieldName { get; set; } = string.Empty;
        public bool IsRequired { get; set; }
        public int MaxLength { get; set; }
        public string DataType { get; set; } = "string";
        public string Description { get; set; } = string.Empty;
        public string? ValidationPattern { get; set; }
        public List<string> SampleValues { get; set; } = new();
    }

    /// <summary>
    /// Batch operation result for multiple operations
    /// </summary>
    public class BatchOperationResult<T>
    {
        public int TotalItems { get; set; }
        public int SuccessCount { get; set; }
        public int FailureCount { get; set; }
        public List<T> SuccessfulItems { get; set; } = new();
        public List<BatchOperationError> Errors { get; set; } = new();
        public TimeSpan ProcessingTime { get; set; }

        /// <summary>
        /// Success rate percentage
        /// </summary>
        public double SuccessRate => TotalItems > 0 ? Math.Round((double)SuccessCount / TotalItems * 100, 2) : 0;
    }

    /// <summary>
    /// Batch operation error details
    /// </summary>
    public class BatchOperationError
    {
        public int Index { get; set; }
        public string ItemIdentifier { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
        public string ErrorCode { get; set; } = string.Empty;
        public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
    }
}