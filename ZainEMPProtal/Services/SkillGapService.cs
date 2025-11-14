using System.Collections.Generic;
using System.Text;
using ZainEMPProtal.Models.SkillGapAnalysis;

namespace ZainEMPProtal.Services
{
    public interface ISkillGapService
    {
        Task<ApiResponse<SkillGapViewModel>> GetViewDataAsync(string employeeNumber);
        Task<ApiResponse<SkillGapViewModel>> GetEmployeeCoursesDataAsync(SkillGapViewModel model);
        Task<ApiResponse<int>> CheckPreviousPhaseAsync(string employeeNumber);
        Task<ApiResponse<AddCourseResult>> AddCoursesAsync(List<AddCourse> data, string managerPF);
        Task<ApiResponse<List<Profiles>>> GetProfilesAsync(string directorPF);
        Task<ApiResponse<Profiles>> GetMyProfileAsync(string directorPF);
        Task<ApiResponse<List<EmployeeCourses>>> GetProfilesCoursesAsync(List<Profiles> profiles);
        Task<ApiResponse<SkillGapViewModel>> GetSubEmployeesListAsync(SkillGapViewModel model);
        Task<ApiResponse<bool>> SubmitProfileAsync(SubmitProfileRequest request);
        Task<ApiResponse<SkillGapViewModel>> RejectProfileAsync(SkillGapViewModel viewModel, RejectProfileRequest request);
        Task<ApiResponse<SkillGapViewModel>> ApproveProfileAsync(SkillGapViewModel viewModel, int id);
        Task<ApiResponse<bool>> AddFeedbackAsync(FeedbackRequest request);
        Task<ApiResponse<PaginatedCourseResult>> GetCoursesAsync(CourseSearchRequest request);
        Task<ApiResponse<Course>> GetCourseByIdAsync(int courseId);
        Task<ApiResponse<Course>> CreateCourseAsync(CreateCourseRequest request);
        Task<ApiResponse<Course>> UpdateCourseAsync(UpdateCourseRequest request);
        Task<ApiResponse<bool>> DeleteCourseAsync(int courseId);
        Task<ApiResponse<List<string>>> GetDepartmentsAsync();
        Task<ApiResponse<List<string>>> GetAreasAsync(string? department = null);
        Task<ApiResponse<List<string>>> GetSkillsAsync(string? area = null);
        Task<ApiResponse<List<string>>> GetLevelsAsync();
        Task<ApiResponse<List<string>>> GetCourseDivisionAsync();
        Task<ApiResponse<BulkImportResult>> BulkImportCoursesAsync(IFormFile file);
        Task<ApiResponse<List<Employee>>> GetAllEmployeesList();

        string GenerateCourseTemplate();
    }
    /// <summary>
    /// Service layer for SkillGap Analysis operations
    /// Implements business logic and coordinates between controller and repository
    /// </summary>
    public class SkillGapService : ISkillGapService
    {
        private readonly ISkillGapRepository _repository;
        private readonly ILogger<SkillGapService> _logger;

        /// <summary>
        /// Constructor for SkillGapService
        /// </summary>
        /// <param name="repository">Repository for data access</param>
        /// <param name="logger">Logger for error tracking</param>
        public SkillGapService(ISkillGapRepository repository, ILogger<SkillGapService> logger)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Get complete view data for an employee including their team and courses
        /// </summary>
        /// <param name="employeeNumber">Employee identification number</param>
        /// <returns>Complete SkillGapViewModel with employee data</returns>
        public async Task<ApiResponse<SkillGapViewModel>> GetViewDataAsync(string employeeNumber)
        {
            try
            {
                _logger.LogInformation("Getting view data for employee: {EmployeeNumber}", employeeNumber);

                // Validate input
                if (string.IsNullOrWhiteSpace(employeeNumber))
                {
                    _logger.LogWarning("GetViewDataAsync called with empty employee number");
                    return new ApiResponse<SkillGapViewModel>
                    {
                        Success = false,
                        Message = "Employee number cannot be empty",
                        Data = null
                    };
                }

                // Get data from repository
                var result = await _repository.GetViewDataAsync(employeeNumber.Trim());

                if (result == null)
                {
                    _logger.LogWarning("Employee not found: {EmployeeNumber}", employeeNumber);
                    return new ApiResponse<SkillGapViewModel>
                    {
                        Success = false,
                        Message = $"Employee with number '{employeeNumber}' not found",
                        Data = null
                    };
                }

                _logger.LogInformation("Successfully retrieved view data for employee: {EmployeeNumber}", employeeNumber);
                return new ApiResponse<SkillGapViewModel>
                {
                    Success = true,
                    Message = "Data retrieved successfully",
                    Data = result
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetViewDataAsync for employee: {EmployeeNumber}", employeeNumber);
                return new ApiResponse<SkillGapViewModel>
                {
                    Success = false,
                    Message = "An unexpected error occurred while retrieving employee data",
                    Data = null
                };
            }
        }

        /// <summary>
        /// Get employee courses data with updated progress information
        /// </summary>
        /// <param name="model">Current SkillGapViewModel</param>
        /// <returns>Updated SkillGapViewModel with course information</returns>
        public async Task<ApiResponse<SkillGapViewModel>> GetEmployeeCoursesDataAsync(SkillGapViewModel model)
        {
            try
            {
                _logger.LogInformation("Getting employee courses data for: {EmployeeNumber}",
                    model?.Employee?.EmployeeNumber);

                // Validate input
                if (model?.Employee?.EmployeeNumber == null)
                {
                    _logger.LogWarning("GetEmployeeCoursesDataAsync called with invalid model");
                    return new ApiResponse<SkillGapViewModel>
                    {
                        Success = false,
                        Message = "Valid employee model is required",
                        Data = null
                    };
                }

                // Get updated data from repository
                var result = await _repository.GetEmployeeCoursesDataAsync(model);

                _logger.LogInformation("Successfully retrieved employee courses data for: {EmployeeNumber}",
                    model.Employee.EmployeeNumber);

                return new ApiResponse<SkillGapViewModel>
                {
                    Success = true,
                    Message = "Employee courses data retrieved successfully",
                    Data = result
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetEmployeeCoursesDataAsync for employee: {EmployeeNumber}",
                    model?.Employee?.EmployeeNumber);
                return new ApiResponse<SkillGapViewModel>
                {
                    Success = false,
                    Message = "An error occurred while retrieving employee courses data",
                    Data = model ?? new SkillGapViewModel()
                };
            }
        }

        /// <summary>
        /// Check if an employee was part of the previous phase
        /// </summary>
        /// <param name="employeeNumber">Employee identification number</param>
        /// <returns>1 if employee was in previous phase, 0 otherwise</returns>
        public async Task<ApiResponse<int>> CheckPreviousPhaseAsync(string employeeNumber)
        {
            try
            {
                _logger.LogInformation("Checking previous phase for employee: {EmployeeNumber}", employeeNumber);

                // Validate input
                if (string.IsNullOrWhiteSpace(employeeNumber))
                {
                    _logger.LogWarning("CheckPreviousPhaseAsync called with empty employee number");
                    return new ApiResponse<int>
                    {
                        Success = false,
                        Message = "Employee number cannot be empty",
                        Data = 0
                    };
                }

                // Check previous phase from repository
                var result = await _repository.CheckPreviousPhaseAsync(employeeNumber.Trim());

                _logger.LogInformation("Previous phase check completed for employee: {EmployeeNumber}, Result: {Result}",
                    employeeNumber, result);

                return new ApiResponse<int>
                {
                    Success = true,
                    Message = "Previous phase check completed successfully",
                    Data = result
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CheckPreviousPhaseAsync for employee: {EmployeeNumber}", employeeNumber);
                return new ApiResponse<int>
                {
                    Success = false,
                    Message = "An error occurred while checking previous phase",
                    Data = 0
                };
            }
        }

        /// <summary>
        /// Add courses for employees with validation and progress tracking
        /// </summary>
        /// <param name="data">List of courses to add/remove</param>
        /// <param name="managerPF">Manager's employee number</param>
        /// <returns>Result with updated course information</returns>
        public async Task<ApiResponse<AddCourseResult>> AddCoursesAsync(List<AddCourse> data, string managerPF)
        {
            try
            {
                _logger.LogInformation("Adding courses for manager: {ManagerPF}, Course count: {Count}",
                    managerPF, data?.Count ?? 0);

                // Validate input
                if (data == null || !data.Any())
                {
                    _logger.LogWarning("AddCoursesAsync called with empty course data");
                    return new ApiResponse<AddCourseResult>
                    {
                        Success = false,
                        Message = "Course data cannot be empty",
                        Data = new AddCourseResult { Result = false }
                    };
                }

                if (string.IsNullOrWhiteSpace(managerPF))
                {
                    _logger.LogWarning("AddCoursesAsync called with empty manager PF");
                    return new ApiResponse<AddCourseResult>
                    {
                        Success = false,
                        Message = "Manager employee number cannot be empty",
                        Data = new AddCourseResult { Result = false }
                    };
                }

                // Validate course data
                var addList = data.Where(x => x.Add).ToList();
                if (!addList.Any())
                {
                    _logger.LogWarning("No courses marked for addition in request");
                    return new ApiResponse<AddCourseResult>
                    {
                        Success = false,
                        Message = "No courses marked for addition",
                        Data = new AddCourseResult { Result = false }
                    };
                }

                // Validate course IDs are numeric
                foreach (var course in addList)
                {
                    if (string.IsNullOrWhiteSpace(course.CourseID) || !int.TryParse(course.CourseID, out _))
                    {
                        _logger.LogWarning("Invalid course ID provided: {CourseID}", course.CourseID);
                        return new ApiResponse<AddCourseResult>
                        {
                            Success = false,
                            Message = $"Invalid course ID: {course.CourseID}",
                            Data = new AddCourseResult { Result = false }
                        };
                    }

                    if (string.IsNullOrWhiteSpace(course.EmployeePF))
                    {
                        _logger.LogWarning("Empty employee PF provided in course data");
                        return new ApiResponse<AddCourseResult>
                        {
                            Success = false,
                            Message = "Employee number cannot be empty in course data",
                            Data = new AddCourseResult { Result = false }
                        };
                    }
                }

                // Add courses through repository
                var success = await _repository.AddCoursesAsync(data, managerPF.Trim());
                var result = new AddCourseResult { Result = success };

                if (success)
                {
                    _logger.LogInformation("Successfully added courses for manager: {ManagerPF}", managerPF);

                    // Get updated data for the response
                    try
                    {
                        var viewModel = new SkillGapViewModel
                        {
                            Employee = new Employee { EmployeeNumber = managerPF.Trim() }
                        };
                        var updatedModel = await _repository.GetEmployeeCoursesDataAsync(viewModel);
                        result.EmployeeCourses = updatedModel.EmployeeCourses ?? new List<EmployeeCourses>();
                        result.Progress = updatedModel.Progress ?? "0/0";
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to get updated course data after addition");
                        // Don't fail the entire operation, just log the warning
                    }

                    return new ApiResponse<AddCourseResult>
                    {
                        Success = true,
                        Message = "Courses added successfully",
                        Data = result
                    };
                }
                else
                {
                    _logger.LogWarning("Failed to add courses for manager: {ManagerPF}", managerPF);
                    return new ApiResponse<AddCourseResult>
                    {
                        Success = false,
                        Message = "Failed to add courses",
                        Data = result
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in AddCoursesAsync for manager: {ManagerPF}", managerPF);
                return new ApiResponse<AddCourseResult>
                {
                    Success = false,
                    Message = "An error occurred while adding courses",
                    Data = new AddCourseResult { Result = false }
                };
            }
        }

        /// <summary>
        /// Get all profiles managed by a director
        /// </summary>
        /// <param name="directorPF">Director's employee number</param>
        /// <returns>List of profiles under the director</returns>
        public async Task<ApiResponse<List<Profiles>>> GetProfilesAsync(string directorPF)
        {
            try
            {
                _logger.LogInformation("Getting profiles for director: {DirectorPF}", directorPF);

                // Validate input
                if (string.IsNullOrWhiteSpace(directorPF))
                {
                    _logger.LogWarning("GetProfilesAsync called with empty director PF");
                    return new ApiResponse<List<Profiles>>
                    {
                        Success = false,
                        Message = "Director employee number cannot be empty",
                        Data = new List<Profiles>()
                    };
                }

                // Get profiles from repository
                var result = await _repository.GetProfilesAsync(directorPF.Trim());

                _logger.LogInformation("Successfully retrieved {Count} profiles for director: {DirectorPF}",
                    result?.Count ?? 0, directorPF);

                return new ApiResponse<List<Profiles>>
                {
                    Success = true,
                    Message = $"Retrieved {result?.Count ?? 0} profiles successfully",
                    Data = result ?? new List<Profiles>()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetProfilesAsync for director: {DirectorPF}", directorPF);
                return new ApiResponse<List<Profiles>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving profiles",
                    Data = new List<Profiles>()
                };
            }
        }

        /// <summary>
        /// Get the current user's own profile
        /// </summary>
        /// <param name="directorPF">Director's employee number</param>
        /// <returns>The director's own profile</returns>
        public async Task<ApiResponse<Profiles>> GetMyProfileAsync(string directorPF)
        {
            try
            {
                _logger.LogInformation("Getting personal profile for director: {DirectorPF}", directorPF);

                // Validate input
                if (string.IsNullOrWhiteSpace(directorPF))
                {
                    _logger.LogWarning("GetMyProfileAsync called with empty director PF");
                    return new ApiResponse<Profiles>
                    {
                        Success = false,
                        Message = "Director employee number cannot be empty",
                        Data = null
                    };
                }

                // Get profile from repository
                var result = await _repository.GetMyProfileAsync(directorPF.Trim());

                if (result == null)
                {
                    _logger.LogInformation("No personal profile found for director: {DirectorPF}", directorPF);
                    return new ApiResponse<Profiles>
                    {
                        Success = true,
                        Message = "No profile found",
                        Data = null
                    };
                }

                _logger.LogInformation("Successfully retrieved personal profile for director: {DirectorPF}", directorPF);
                return new ApiResponse<Profiles>
                {
                    Success = true,
                    Message = "Profile retrieved successfully",
                    Data = result
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetMyProfileAsync for director: {DirectorPF}", directorPF);
                return new ApiResponse<Profiles>
                {
                    Success = false,
                    Message = "An error occurred while retrieving personal profile",
                    Data = null
                };
            }
        }

        /// <summary>
        /// Get all courses associated with given profiles
        /// </summary>
        /// <param name="profiles">List of profiles to get courses for</param>
        /// <returns>List of employee courses for the profiles</returns>
        public async Task<ApiResponse<List<EmployeeCourses>>> GetProfilesCoursesAsync(List<Profiles> profiles)
        {
            try
            {
                _logger.LogInformation("Getting courses for {Count} profiles", profiles?.Count ?? 0);

                // Validate input
                if (profiles == null)
                {
                    _logger.LogWarning("GetProfilesCoursesAsync called with null profiles");
                    return new ApiResponse<List<EmployeeCourses>>
                    {
                        Success = false,
                        Message = "Profiles list cannot be null",
                        Data = new List<EmployeeCourses>()
                    };
                }

                if (!profiles.Any())
                {
                    _logger.LogInformation("No profiles provided, returning empty course list");
                    return new ApiResponse<List<EmployeeCourses>>
                    {
                        Success = true,
                        Message = "No profiles provided",
                        Data = new List<EmployeeCourses>()
                    };
                }

                // Get courses from repository
                var result = await _repository.GetProfilesCoursesAsync(profiles);

                _logger.LogInformation("Successfully retrieved {Count} courses for profiles", result?.Count ?? 0);
                return new ApiResponse<List<EmployeeCourses>>
                {
                    Success = true,
                    Message = $"Retrieved {result?.Count ?? 0} courses successfully",
                    Data = result ?? new List<EmployeeCourses>()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetProfilesCoursesAsync");
                return new ApiResponse<List<EmployeeCourses>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving profile courses",
                    Data = new List<EmployeeCourses>()
                };
            }
        }

        /// <summary>
        /// Get list of sub-employees (direct reports and their reports)
        /// </summary>
        /// <param name="model">Current SkillGapViewModel</param>
        /// <returns>Updated model with sub-employees list</returns>
        public async Task<ApiResponse<SkillGapViewModel>> GetSubEmployeesListAsync(SkillGapViewModel model)
        {
            try
            {
                _logger.LogInformation("Getting sub-employees list for: {EmployeeNumber}",
                    model?.Employee?.EmployeeNumber);

                // Validate input
                if (model?.Employee?.EmployeeNumber == null)
                {
                    _logger.LogWarning("GetSubEmployeesListAsync called with invalid model");
                    return new ApiResponse<SkillGapViewModel>
                    {
                        Success = false,
                        Message = "Valid employee model is required",
                        Data = null
                    };
                }

                // Get sub-employees from repository
                var result = await _repository.GetSubEmployeesListAsync(model);

                _logger.LogInformation("Successfully retrieved sub-employees list for: {EmployeeNumber}, Count: {Count}",
                    model.Employee.EmployeeNumber, result?.SubEmployeesList?.Count ?? 0);

                return new ApiResponse<SkillGapViewModel>
                {
                    Success = true,
                    Message = "Sub-employees list retrieved successfully",
                    Data = result
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetSubEmployeesListAsync for employee: {EmployeeNumber}",
                    model?.Employee?.EmployeeNumber);
                return new ApiResponse<SkillGapViewModel>
                {
                    Success = false,
                    Message = "An error occurred while retrieving sub-employees list",
                    Data = model ?? new SkillGapViewModel()
                };
            }
        }

        /// <summary>
        /// Submit a profile for approval
        /// </summary>
        /// <param name="request">Submit profile request details</param>
        /// <returns>Success status of the submission</returns>
        public async Task<ApiResponse<bool>> SubmitProfileAsync(SubmitProfileRequest request)
        {
            try
            {
                _logger.LogInformation("Submitting profile for employee: {EmployeeNumber}", request?.EmployeeNumber);

                // Validate input
                if (request == null)
                {
                    _logger.LogWarning("SubmitProfileAsync called with null request");
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Submit profile request cannot be null",
                        Data = false
                    };
                }

                if (string.IsNullOrWhiteSpace(request.EmployeeNumber))
                {
                    _logger.LogWarning("SubmitProfileAsync called with empty employee number");
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Employee number cannot be empty",
                        Data = false
                    };
                }

                if (string.IsNullOrWhiteSpace(request.SupervisorNumber))
                {
                    _logger.LogWarning("SubmitProfileAsync called with empty supervisor number");
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Supervisor number cannot be empty",
                        Data = false
                    };
                }

                if (string.IsNullOrWhiteSpace(request.ManagerFullName))
                {
                    _logger.LogWarning("SubmitProfileAsync called with empty manager name");
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Manager full name cannot be empty",
                        Data = false
                    };
                }

                // Submit profile through repository
                await _repository.SubmitProfileAsync(
                    request.EmployeeNumber.Trim(),
                    request.SupervisorNumber.Trim(),
                    request.ManagerFullName.Trim(),
                    request.IsDirector
                );

                _logger.LogInformation("Successfully submitted profile for employee: {EmployeeNumber}",
                    request.EmployeeNumber);

                return new ApiResponse<bool>
                {
                    Success = true,
                    Message = "Profile submitted successfully",
                    Data = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SubmitProfileAsync for employee: {EmployeeNumber}",
                    request?.EmployeeNumber);
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An error occurred while submitting profile",
                    Data = false
                };
            }
        }

        /// <summary>
        /// Reject a submitted profile with reason
        /// </summary>
        /// <param name="viewModel">Current view model</param>
        /// <param name="request">Rejection request details</param>
        /// <returns>Updated view model after rejection</returns>
        public async Task<ApiResponse<SkillGapViewModel>> RejectProfileAsync(SkillGapViewModel viewModel, RejectProfileRequest request)
        {
            try
            {
                _logger.LogInformation("Rejecting profile ID: {ProfileId}, Reason: {Reason}",
                    request?.Id, request?.RejectionReason);

                // Validate input
                if (viewModel?.Employee?.EmployeeNumber == null)
                {
                    _logger.LogWarning("RejectProfileAsync called with invalid view model");
                    return new ApiResponse<SkillGapViewModel>
                    {
                        Success = false,
                        Message = "Valid view model is required",
                        Data = null
                    };
                }

                if (request == null)
                {
                    _logger.LogWarning("RejectProfileAsync called with null request");
                    return new ApiResponse<SkillGapViewModel>
                    {
                        Success = false,
                        Message = "Reject request cannot be null",
                        Data = viewModel
                    };
                }

                if (request.Id <= 0)
                {
                    _logger.LogWarning("RejectProfileAsync called with invalid profile ID: {Id}", request.Id);
                    return new ApiResponse<SkillGapViewModel>
                    {
                        Success = false,
                        Message = "Valid profile ID is required",
                        Data = viewModel
                    };
                }

                if (string.IsNullOrWhiteSpace(request.RejectionReason))
                {
                    _logger.LogWarning("RejectProfileAsync called with empty rejection reason");
                    return new ApiResponse<SkillGapViewModel>
                    {
                        Success = false,
                        Message = "Rejection reason cannot be empty",
                        Data = viewModel
                    };
                }

                // Reject profile through repository
                var result = await _repository.RejectProfileAsync(
                    viewModel,
                    request.Id,
                    request.RejectionReason.Trim(),
                    request.SendToHR
                );

                _logger.LogInformation("Successfully rejected profile ID: {ProfileId}", request.Id);
                return new ApiResponse<SkillGapViewModel>
                {
                    Success = true,
                    Message = "Profile rejected successfully",
                    Data = result
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in RejectProfileAsync for profile ID: {ProfileId}", request?.Id);
                return new ApiResponse<SkillGapViewModel>
                {
                    Success = false,
                    Message = "An error occurred while rejecting profile",
                    Data = viewModel ?? new SkillGapViewModel()
                };
            }
        }

        /// <summary>
        /// Approve a submitted profile
        /// </summary>
        /// <param name="viewModel">Current view model</param>
        /// <param name="id">Profile ID to approve</param>
        /// <returns>Updated view model after approval</returns>
        public async Task<ApiResponse<SkillGapViewModel>> ApproveProfileAsync(SkillGapViewModel viewModel, int id)
        {
            try
            {
                _logger.LogInformation("Approving profile ID: {ProfileId}", id);

                // Validate input
                if (viewModel?.Employee?.EmployeeNumber == null)
                {
                    _logger.LogWarning("ApproveProfileAsync called with invalid view model");
                    return new ApiResponse<SkillGapViewModel>
                    {
                        Success = false,
                        Message = "Valid view model is required",
                        Data = null
                    };
                }

                if (id <= 0)
                {
                    _logger.LogWarning("ApproveProfileAsync called with invalid profile ID: {Id}", id);
                    return new ApiResponse<SkillGapViewModel>
                    {
                        Success = false,
                        Message = "Valid profile ID is required",
                        Data = viewModel
                    };
                }

                // Approve profile through repository
                var result = await _repository.ApproveProfileAsync(viewModel, id);

                _logger.LogInformation("Successfully approved profile ID: {ProfileId}", id);
                return new ApiResponse<SkillGapViewModel>
                {
                    Success = true,
                    Message = "Profile approved successfully",
                    Data = result
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ApproveProfileAsync for profile ID: {ProfileId}", id);
                return new ApiResponse<SkillGapViewModel>
                {
                    Success = false,
                    Message = "An error occurred while approving profile",
                    Data = viewModel ?? new SkillGapViewModel()
                };
            }
        }

        /// <summary>
        /// Add feedback from an employee
        /// </summary>
        /// <param name="request">Feedback request details</param>
        /// <returns>Success status of feedback submission</returns>
        public async Task<ApiResponse<bool>> AddFeedbackAsync(FeedbackRequest request)
        {
            try
            {
                _logger.LogInformation("Adding feedback for employee: {EmployeeNumber}", request?.EmployeeNumber);

                // Validate input
                if (request == null)
                {
                    _logger.LogWarning("AddFeedbackAsync called with null request");
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Feedback request cannot be null",
                        Data = false
                    };
                }

                if (string.IsNullOrWhiteSpace(request.EmployeeNumber))
                {
                    _logger.LogWarning("AddFeedbackAsync called with empty employee number");
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Employee number cannot be empty",
                        Data = false
                    };
                }

                if (string.IsNullOrWhiteSpace(request.EmployeeName))
                {
                    _logger.LogWarning("AddFeedbackAsync called with empty employee name");
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Employee name cannot be empty",
                        Data = false
                    };
                }

                if (string.IsNullOrWhiteSpace(request.Feedback))
                {
                    _logger.LogWarning("AddFeedbackAsync called with empty feedback");
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Feedback cannot be empty",
                        Data = false
                    };
                }

                // Clean and validate course-related fields
                var area = string.IsNullOrWhiteSpace(request.Area) ? string.Empty : request.Area.Trim();
                var skill = string.IsNullOrWhiteSpace(request.Skill) ? string.Empty : request.Skill.Trim();
                var course = string.IsNullOrWhiteSpace(request.Course) ? string.Empty : request.Course.Trim();

                // Add feedback through repository
                await _repository.AddFeedbackAsync(
                    request.EmployeeNumber.Trim(),
                    request.EmployeeName.Trim(),
                    request.Feedback.Trim(),
                    area,
                    skill,
                    course
                );

                _logger.LogInformation("Successfully added feedback for employee: {EmployeeNumber}",
                    request.EmployeeNumber);

                return new ApiResponse<bool>
                {
                    Success = true,
                    Message = "Feedback added successfully",
                    Data = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in AddFeedbackAsync for employee: {EmployeeNumber}",
                    request?.EmployeeNumber);
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An error occurred while adding feedback",
                    Data = false
                };
            }
        }
        /// <summary>
        /// Get courses with search and pagination
        /// </summary>
        /// <param name="request">Search and pagination parameters</param>
        /// <returns>Paginated list of courses</returns>
        public async Task<ApiResponse<PaginatedCourseResult>> GetCoursesAsync(CourseSearchRequest request)
        {
            try
            {
                _logger.LogInformation("Getting courses with search criteria");

                // Validate pagination parameters
                if (request.PageNumber < 1)
                    request.PageNumber = 1;

                if (request.PageSize < 1 || request.PageSize > 100)
                    request.PageSize = 10;

                var result = await _repository.GetCoursesAsync(request);

                _logger.LogInformation("Retrieved {Count} courses from page {PageNumber}",
                    result.Data?.Courses?.Count ?? 0, request.PageNumber);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetCoursesAsync");
                return new ApiResponse<PaginatedCourseResult>
                {
                    Success = false,
                    Message = "An error occurred while retrieving courses",
                    Data = new PaginatedCourseResult()
                };
            }
        }

        /// <summary>
        /// Get course by ID
        /// </summary>
        /// <param name="courseId">Course ID</param>
        /// <returns>Course details</returns>
        public async Task<ApiResponse<Course>> GetCourseByIdAsync(int courseId)
        {
            try
            {
                _logger.LogInformation("Getting course by ID: {CourseId}", courseId);

                if (courseId <= 0)
                {
                    _logger.LogWarning("Invalid course ID provided: {CourseId}", courseId);
                    return new ApiResponse<Course>
                    {
                        Success = false,
                        Message = "Course ID must be greater than 0",
                        Data = null
                    };
                }

                var result = await _repository.GetCourseByIdAsync(courseId);

                _logger.LogInformation("Course retrieval completed for ID: {CourseId}, Found: {Found}",
                    courseId, result.Success);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetCourseByIdAsync for ID: {CourseId}", courseId);
                return new ApiResponse<Course>
                {
                    Success = false,
                    Message = "An error occurred while retrieving the course",
                    Data = null
                };
            }
        }

        /// <summary>
        /// Create new course with validation
        /// </summary>
        /// <param name="request">Course creation data</param>
        /// <returns>Created course details</returns>
        public async Task<ApiResponse<Course>> CreateCourseAsync(CreateCourseRequest request)
        {
            try
            {
                _logger.LogInformation("Creating new course: {CourseNo}", request?.CourseNo);

                // Validate input
                if (request == null)
                {
                    _logger.LogWarning("CreateCourseAsync called with null request");
                    return new ApiResponse<Course>
                    {
                        Success = false,
                        Message = "Course data is required",
                        Data = null
                    };
                }

                // Additional business validation
                if (string.IsNullOrWhiteSpace(request.CourseNo))
                {
                    return new ApiResponse<Course>
                    {
                        Success = false,
                        Message = "Course number is required",
                        Data = null
                    };
                }

                if (string.IsNullOrWhiteSpace(request.CourseName))
                {
                    return new ApiResponse<Course>
                    {
                        Success = false,
                        Message = "Course name is required",
                        Data = null
                    };
                }

                if (string.IsNullOrWhiteSpace(request.MainDepartment))
                {
                    return new ApiResponse<Course>
                    {
                        Success = false,
                        Message = "Main department is required",
                        Data = null
                    };
                }

                if (string.IsNullOrWhiteSpace(request.Area))
                {
                    return new ApiResponse<Course>
                    {
                        Success = false,
                        Message = "Area is required",
                        Data = null
                    };
                }

                if (string.IsNullOrWhiteSpace(request.Skill))
                {
                    return new ApiResponse<Course>
                    {
                        Success = false,
                        Message = "Skill is required",
                        Data = null
                    };
                }

                // Validate URL format if provided
                if (!string.IsNullOrWhiteSpace(request.Link))
                {
                    if (!Uri.TryCreate(request.Link, UriKind.Absolute, out _))
                    {
                        return new ApiResponse<Course>
                        {
                            Success = false,
                            Message = "Invalid URL format for course link",
                            Data = null
                        };
                    }
                }

                var result = await _repository.CreateCourseAsync(request);

                if (result.Success)
                {
                    _logger.LogInformation("Successfully created course: {CourseNo} with ID: {CourseId}",
                        request.CourseNo, result.Data?.Id);
                }
                else
                {
                    _logger.LogWarning("Failed to create course: {CourseNo}, Reason: {Message}",
                        request.CourseNo, result.Message);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateCourseAsync for course: {CourseNo}", request?.CourseNo);
                return new ApiResponse<Course>
                {
                    Success = false,
                    Message = "An error occurred while creating the course",
                    Data = null
                };
            }
        }

        /// <summary>
        /// Update existing course with validation
        /// </summary>
        /// <param name="request">Course update data</param>
        /// <returns>Updated course details</returns>
        public async Task<ApiResponse<Course>> UpdateCourseAsync(UpdateCourseRequest request)
        {
            try
            {
                _logger.LogInformation("Updating course ID: {CourseId}", request?.ID);

                // Validate input
                if (request == null)
                {
                    _logger.LogWarning("UpdateCourseAsync called with null request");
                    return new ApiResponse<Course>
                    {
                        Success = false,
                        Message = "Course data is required",
                        Data = null
                    };
                }

                if (request.ID <= 0)
                {
                    return new ApiResponse<Course>
                    {
                        Success = false,
                        Message = "Valid course ID is required",
                        Data = null
                    };
                }

                // Additional business validation
                if (string.IsNullOrWhiteSpace(request.CourseNo))
                {
                    return new ApiResponse<Course>
                    {
                        Success = false,
                        Message = "Course number is required",
                        Data = null
                    };
                }

                if (string.IsNullOrWhiteSpace(request.CourseName))
                {
                    return new ApiResponse<Course>
                    {
                        Success = false,
                        Message = "Course name is required",
                        Data = null
                    };
                }

                if (string.IsNullOrWhiteSpace(request.MainDepartment))
                {
                    return new ApiResponse<Course>
                    {
                        Success = false,
                        Message = "Main department is required",
                        Data = null
                    };
                }

                if (string.IsNullOrWhiteSpace(request.Area))
                {
                    return new ApiResponse<Course>
                    {
                        Success = false,
                        Message = "Area is required",
                        Data = null
                    };
                }

                if (string.IsNullOrWhiteSpace(request.Skill))
                {
                    return new ApiResponse<Course>
                    {
                        Success = false,
                        Message = "Skill is required",
                        Data = null
                    };
                }

                // Validate URL format if provided
                if (!string.IsNullOrWhiteSpace(request.Link))
                {
                    if (!Uri.TryCreate(request.Link, UriKind.Absolute, out _))
                    {
                        return new ApiResponse<Course>
                        {
                            Success = false,
                            Message = "Invalid URL format for course link",
                            Data = null
                        };
                    }
                }

                var result = await _repository.UpdateCourseAsync(request);

                if (result.Success)
                {
                    _logger.LogInformation("Successfully updated course ID: {CourseId}", request.ID);
                }
                else
                {
                    _logger.LogWarning("Failed to update course ID: {CourseId}, Reason: {Message}",
                        request.ID, result.Message);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in UpdateCourseAsync for course ID: {CourseId}", request?.ID);
                return new ApiResponse<Course>
                {
                    Success = false,
                    Message = "An error occurred while updating the course",
                    Data = null
                };
            }
        }

        /// <summary>
        /// Delete course with business rule validation
        /// </summary>
        /// <param name="courseId">Course ID to delete</param>
        /// <returns>Success status</returns>
        public async Task<ApiResponse<bool>> DeleteCourseAsync(int courseId)
        {
            try
            {
                _logger.LogInformation("Deleting course ID: {CourseId}", courseId);

                if (courseId <= 0)
                {
                    _logger.LogWarning("Invalid course ID provided for deletion: {CourseId}", courseId);
                    return new ApiResponse<bool>
                    {
                        Success = false,
                        Message = "Course ID must be greater than 0",
                        Data = false
                    };
                }

                var result = await _repository.DeleteCourseAsync(courseId);

                if (result.Success)
                {
                    _logger.LogInformation("Successfully deleted course ID: {CourseId}", courseId);
                }
                else
                {
                    _logger.LogWarning("Failed to delete course ID: {CourseId}, Reason: {Message}",
                        courseId, result.Message);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in DeleteCourseAsync for course ID: {CourseId}", courseId);
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "An error occurred while deleting the course",
                    Data = false
                };
            }
        }

        /// <summary>
        /// Get all available departments
        /// </summary>
        /// <returns>List of department names</returns>
        public async Task<ApiResponse<List<string>>> GetDepartmentsAsync()
        {
            try
            {
                _logger.LogInformation("Getting all departments");

                var result = await _repository.GetDepartmentsAsync();

                _logger.LogInformation("Retrieved {Count} departments", result.Data?.Count ?? 0);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetDepartmentsAsync");
                return new ApiResponse<List<string>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving departments",
                    Data = new List<string>()
                };
            }
        }

        /// <summary>
        /// Get areas, optionally filtered by department
        /// </summary>
        /// <param name="department">Optional department filter</param>
        /// <returns>List of area names</returns>
        public async Task<ApiResponse<List<string>>> GetAreasAsync(string? department = null)
        {
            try
            {
                _logger.LogInformation("Getting areas for department: {Department}", department ?? "All");

                var result = await _repository.GetAreasAsync(department);

                _logger.LogInformation("Retrieved {Count} areas", result.Data?.Count ?? 0);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAreasAsync");
                return new ApiResponse<List<string>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving areas",
                    Data = new List<string>()
                };
            }
        }

        /// <summary>
        /// Get skills, optionally filtered by area
        /// </summary>
        /// <param name="area">Optional area filter</param>
        /// <returns>List of skill names</returns>
        public async Task<ApiResponse<List<string>>> GetSkillsAsync(string? area = null)
        {
            try
            {
                _logger.LogInformation("Getting skills for area: {Area}", area ?? "All");

                var result = await _repository.GetSkillsAsync(area);

                _logger.LogInformation("Retrieved {Count} skills", result.Data?.Count ?? 0);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetSkillsAsync");
                return new ApiResponse<List<string>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving skills",
                    Data = new List<string>()
                };
            }
        }

        /// <summary>
        /// Get all available course levels
        /// </summary>
        /// <returns>List of level names</returns>
        public async Task<ApiResponse<List<string>>> GetLevelsAsync()
        {
            try
            {
                _logger.LogInformation("Getting all course levels");

                var result = await _repository.GetLevelsAsync();

                _logger.LogInformation("Retrieved {Count} levels", result.Data?.Count ?? 0);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetLevelsAsync");
                return new ApiResponse<List<string>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving levels",
                    Data = new List<string>()
                };
            }
        }
# region GetCourseDivisionAsync

        public async Task<ApiResponse<List<string>>> GetCourseDivisionAsync()
        {
            try
            {
                _logger.LogInformation("Getting all course levels");

                var result = await _repository.GetCourseDivisionAsync();

                _logger.LogInformation("Retrieved {Count} levels", result.Data?.Count ?? 0);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetLevelsAsync");
                return new ApiResponse<List<string>>
                {
                    Success = false,
                    Message = "An error occurred while retrieving levels",
                    Data = new List<string>()
                };
            }
        }

        #endregion

        /// <summary>
        /// Bulk import courses from CSV file
        /// </summary>
        /// <param name="file">CSV file containing course data</param>
        /// <returns>Import result with success/failure counts</returns>
        public async Task<ApiResponse<BulkImportResult>> BulkImportCoursesAsync(IFormFile file)
        {
            var startTime = DateTime.UtcNow;
            var result = new BulkImportResult
            {
                FileName = file.FileName,
                FileSizeBytes = file.Length,
                ProcessedAt = startTime
            };

            try
            {
                _logger.LogInformation("Starting bulk import for file: {FileName}, Size: {FileSize} bytes",
                    file.FileName, file.Length);

                // Read file content
                string csvContent;
                using var reader = new StreamReader(file.OpenReadStream());
                csvContent = await reader.ReadToEndAsync();

                if (string.IsNullOrWhiteSpace(csvContent))
                {
                    _logger.LogWarning("CSV file is empty or contains no readable content");
                    return new ApiResponse<BulkImportResult>
                    {
                        Success = false,
                        Message = "CSV file is empty or contains no readable content",
                        Data = result
                    };
                }

                // Parse CSV content
                var lines = csvContent.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

                if (lines.Length < 2)
                {
                    result.Errors.Add("CSV file must contain at least a header row and one data row");
                    return new ApiResponse<BulkImportResult>
                    {
                        Success = false,
                        Message = "CSV file must contain at least a header row and one data row",
                        Data = result
                    };
                }

                // Validate and normalize header
                var header = lines[0].Trim();
                var expectedHeaders = new[] { "CourseNo", "MainDepartment", "Area", "Skill", "CourseName", "Level", "Link", "CourseDivision" };
                var expectedHeaderString = string.Join(",", expectedHeaders);

                // Parse header to check structure
                var headerFields = ParseCsvLine(header);
                if (headerFields == null || headerFields.Length < 5) // Minimum required fields
                {
                    result.Errors.Add($"Invalid CSV header format. Expected: {expectedHeaderString}");
                    return new ApiResponse<BulkImportResult>
                    {
                        Success = false,
                        Message = "Invalid CSV header format",
                        Data = result
                    };
                }

                // Normalize header field names (trim and compare case-insensitive)
                var normalizedHeader = headerFields.Select(h => h?.Trim().ToLowerInvariant()).ToArray();
                var expectedNormalized = expectedHeaders.Select(h => h.ToLowerInvariant()).ToArray();

                // Check if we have the minimum required fields (first 5 are required)
                var missingRequired = expectedNormalized.Take(5).Where(expected =>
                    !normalizedHeader.Contains(expected)).ToList();

                if (missingRequired.Any())
                {
                    result.Errors.Add($"Missing required header fields: {string.Join(", ", missingRequired)}");
                    return new ApiResponse<BulkImportResult>
                    {
                        Success = false,
                        Message = "Missing required header fields",
                        Data = result
                    };
                }

                _logger.LogInformation("CSV header validation passed. Processing {RowCount} data rows", lines.Length - 1);

                // Process data rows
                var importedCourses = new List<Course>();
                var duplicateCourseNumbers = new HashSet<string>();

                for (int i = 1; i < lines.Length; i++)
                {
                    var line = lines[i].Trim();
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        result.SkippedCount++;
                        continue; // Skip empty lines
                    }

                    result.TotalProcessed++;
                    var rowNumber = i + 1;

                    try
                    {
                        // Parse the CSV line
                        var course = ParseCsvLineToCourse(line, rowNumber, headerFields);
                        if (course == null)
                        {
                            result.Errors.Add($"Row {rowNumber}: Failed to parse course data");
                            result.FailureCount++;
                            continue;
                        }

                        // Check for duplicate course numbers within the file
                        if (duplicateCourseNumbers.Contains(course.CourseNo.ToLowerInvariant()))
                        {
                            result.Errors.Add($"Row {rowNumber}: Duplicate course number '{course.CourseNo}' found in file");
                            result.FailureCount++;
                            continue;
                        }
                        duplicateCourseNumbers.Add(course.CourseNo.ToLowerInvariant());

                        // Validate course data
                        var validationResult = ValidateCourseData(course, rowNumber);
                        if (!validationResult.IsValid)
                        {
                            result.Errors.AddRange(validationResult.Errors);
                            result.FailureCount++;
                            continue;
                        }

                        // Add warnings if any
                        if (validationResult.Warnings.Any())
                        {
                            result.Warnings.AddRange(validationResult.Warnings);
                        }

                        // Create course through repository
                        var createRequest = new CreateCourseRequest
                        {
                            CourseNo = course.CourseNo?.Trim(),
                            MainDepartment = course.MainDepartment?.Trim(),
                            Area = course.Area?.Trim(),
                            Skill = course.Skill?.Trim(),
                            CourseName = course.Name?.Trim(),
                            Level = course.Level?.Trim(),
                            Link = course.Link?.Trim(),
                            CourseDivision = course.CourseDivision?.Trim()
                        };

                        var createResult = await _repository.CreateCourseAsync(createRequest);
                        if (createResult.Success && createResult.Data != null)
                        {
                            importedCourses.Add(createResult.Data);
                            result.SuccessCount++;

                            _logger.LogDebug("Successfully imported course: {CourseNo} from row {RowNumber}",
                                course.CourseNo, rowNumber);
                        }
                        else
                        {
                            var errorMessage = $"Row {rowNumber}: {createResult.Message ?? "Failed to create course"}";
                            result.Errors.Add(errorMessage);
                            result.FailureCount++;

                            _logger.LogWarning("Failed to import course from row {RowNumber}: {Error}",
                                rowNumber, createResult.Message);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error processing row {RowNumber}", rowNumber);
                        result.Errors.Add($"Row {rowNumber}: {ex.Message}");
                        result.FailureCount++;
                    }

                    // Progress logging every 100 rows
                    if (result.TotalProcessed % 100 == 0)
                    {
                        _logger.LogInformation("Processed {Processed} rows - Success: {Success}, Failed: {Failed}",
                            result.TotalProcessed, result.SuccessCount, result.FailureCount);
                    }
                }

                // Set final results
                result.ImportedCourses = importedCourses;
                result.ProcessingTime = DateTime.UtcNow - startTime;

                // Generate summary message
                var message = $"Import completed. {result.SuccessCount} courses imported successfully, " +
                             $"{result.FailureCount} failed, {result.SkippedCount} skipped. " +
                             $"Processing time: {result.ProcessingTime.TotalSeconds:F2} seconds";

                _logger.LogInformation("Bulk import completed - File: {FileName}, Total: {Total}, Success: {Success}, " +
                                      "Failed: {Failed}, Skipped: {Skipped}, Duration: {Duration}ms",
                    file.FileName, result.TotalProcessed, result.SuccessCount, result.FailureCount,
                    result.SkippedCount, result.ProcessingTime.TotalMilliseconds);

                // Determine overall success
                var overallSuccess = result.SuccessCount > 0 && result.FailureCount == 0;
                var isPartialSuccess = result.SuccessCount > 0 && result.FailureCount > 0;

                if (overallSuccess)
                {
                    return new ApiResponse<BulkImportResult>
                    {
                        Success = true,
                        Message = message,
                        Data = result
                    };
                }
                else if (isPartialSuccess)
                {
                    return new ApiResponse<BulkImportResult>
                    {
                        Success = true, // Partial success is still considered success
                        Message = $"Partial import success. {message}",
                        Data = result
                    };
                }
                else
                {
                    return new ApiResponse<BulkImportResult>
                    {
                        Success = false,
                        Message = result.FailureCount > 0 ?
                            $"Import failed. {message}" :
                            "No valid courses found in the file",
                        Data = result
                    };
                }
            }
            catch (Exception ex)
            {
                result.ProcessingTime = DateTime.UtcNow - startTime;
                result.Errors.Add($"Unexpected error during import: {ex.Message}");

                _logger.LogError(ex, "Unexpected error in BulkImportCoursesAsync for file: {FileName}", file.FileName);

                return new ApiResponse<BulkImportResult>
                {
                    Success = false,
                    Message = "An unexpected error occurred during bulk import",
                    Data = result
                };
            }
        }

        /// <summary>
        /// Parse a CSV line into a Course object
        /// </summary>
        /// <param name="line">CSV line</param>
        /// <param name="lineNumber">Line number for error reporting</param>
        /// <param name="headerFields">Header fields for mapping</param>
        /// <returns>Parsed Course object or null if parsing fails</returns>
        private Course ParseCsvLineToCourse(string line, int lineNumber, string[] headerFields)
        {
            try
            {
                var values = ParseCsvLine(line);

                if (values == null || values.Length < 5) // Minimum required fields
                {
                    _logger.LogWarning("Insufficient columns in row {LineNumber}: expected at least 5, got {Count}",
                        lineNumber, values?.Length ?? 0);
                    return null;
                }

                // Create mapping dictionary for flexible field ordering
                var fieldMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < Math.Min(headerFields.Length, values.Length); i++)
                {
                    var headerName = headerFields[i]?.Trim();
                    var value = values[i]?.Trim();
                    if (!string.IsNullOrEmpty(headerName))
                    {
                        fieldMap[headerName] = value ?? string.Empty;
                    }
                }

                return new Course
                {
                    CourseNo = GetFieldValue(fieldMap, "CourseNo"),
                    MainDepartment = GetFieldValue(fieldMap, "MainDepartment"),
                    Area = GetFieldValue(fieldMap, "Area"),
                    Skill = GetFieldValue(fieldMap, "Skill"),
                    Name = GetFieldValue(fieldMap, "CourseName"),
                    Level = GetFieldValue(fieldMap, "Level"),
                    Link = GetFieldValue(fieldMap, "Link"),
                    CourseDivision = GetFieldValue(fieldMap, "CourseDivision")
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error parsing CSV line {LineNumber}: {Line}", lineNumber, line);
                return null;
            }
        }

        /// <summary>
        /// Get field value from mapping dictionary with fallback
        /// </summary>
        private static string GetFieldValue(Dictionary<string, string> fieldMap, string fieldName)
        {
            return fieldMap.TryGetValue(fieldName, out var value) ? value ?? string.Empty : string.Empty;
        }

        /// <summary>
        /// Parse CSV line handling quoted fields and escaped quotes
        /// </summary>
        /// <param name="line">CSV line</param>
        /// <returns>Array of values</returns>
        private string[] ParseCsvLine(string line)
        {
            if (string.IsNullOrEmpty(line))
                return Array.Empty<string>();

            var values = new List<string>();
            var current = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        // Escaped quote ("")
                        current.Append('"');
                        i++; // Skip the next quote
                    }
                    else
                    {
                        // Toggle quote mode
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ',' && !inQuotes)
                {
                    // Field separator outside quotes
                    values.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }

            // Add the last field
            values.Add(current.ToString());

            return values.ToArray();
        }
        /// <summary>
        /// Generate CSV template for course upload
        /// </summary>
        /// <returns>CSV template content as string</returns>
        public string GenerateCourseTemplate()
        {
            try
            {
                _logger.LogInformation("Generating course upload template");

                var template = new StringBuilder();

                // Add header with all required and optional fields
                template.AppendLine("CourseNo,MainDepartment,Area,Skill,CourseName,Level,Link,CourseDivision");

                // Add sample data rows with realistic examples
                var sampleCourses = new[]
                {
            new
            {
                CourseNo = "C001",
                MainDepartment = "Information Technology",
                Area = "Programming",
                Skill = "C#",
                CourseName = "Introduction to C# Programming",
                Level = "Beginner",
                Link = "https://example.com/courses/csharp-intro",
                CourseDivision = "Software Development"
            },
            new
            {
                CourseNo = "C002",
                MainDepartment = "Information Technology",
                Area = "Programming",
                Skill = "Java",
                CourseName = "Advanced Java Development",
                Level = "Advanced",
                Link = "https://example.com/courses/java-advanced",
                CourseDivision = "Software Development"
            },
            new
            {
                CourseNo = "C003",
                MainDepartment = "Human Resources",
                Area = "Training",
                Skill = "Leadership",
                CourseName = "Leadership Skills for Managers",
                Level = "Intermediate",
                Link = "https://example.com/courses/leadership",
                CourseDivision = "Management Development"
            },
            new
            {
                CourseNo = "C004",
                MainDepartment = "Finance",
                Area = "Analysis",
                Skill = "Excel",
                CourseName = "Advanced Excel for Financial Analysis",
                Level = "Advanced",
                Link = "https://example.com/courses/excel-finance",
                CourseDivision = "Data Analysis"
            },
            new
            {
                CourseNo = "C005",
                MainDepartment = "Marketing",
                Area = "Digital Marketing",
                Skill = "SEO",
                CourseName = "Search Engine Optimization Fundamentals",
                Level = "Beginner",
                Link = "https://example.com/courses/seo-basics",
                CourseDivision = "Digital Strategy"
            }
        };

                // Add sample rows to template
                foreach (var course in sampleCourses)
                {
                    template.AppendLine($"{EscapeCsvField(course.CourseNo)},{EscapeCsvField(course.MainDepartment)}," +
                                      $"{EscapeCsvField(course.Area)},{EscapeCsvField(course.Skill)}," +
                                      $"{EscapeCsvField(course.CourseName)},{EscapeCsvField(course.Level)}," +
                                      $"{EscapeCsvField(course.Link)},{EscapeCsvField(course.CourseDivision)}");
                }

                _logger.LogInformation("Course template generated successfully with {SampleCount} sample rows",
                    sampleCourses.Length);

                return template.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating course template");

                // Return basic template if there's an error
                return "CourseNo,MainDepartment,Area,Skill,CourseName,Level,Link,CourseDivision\n" +
                       "C001,IT,Programming,C#,Introduction to C# Programming,Beginner,https://example.com/course1,Software Development\n";
            }
        }

        /// <summary>
        /// Escape CSV field value by adding quotes if necessary
        /// </summary>
        /// <param name="field">Field value to escape</param>
        /// <returns>Escaped field value</returns>
        private static string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field))
                return string.Empty;

            // Add quotes if field contains comma, quote, or newline
            if (field.Contains(',') || field.Contains('"') || field.Contains('\n') || field.Contains('\r'))
            {
                // Escape internal quotes by doubling them
                var escaped = field.Replace("\"", "\"\"");
                return $"\"{escaped}\"";
            }

            return field;
        }

        /// <summary>
        /// Validate course data before import with enhanced validation
        /// </summary>
        /// <param name="course">Course to validate</param>
        /// <param name="rowNumber">Row number for error reporting</param>
        /// <returns>Validation result</returns>
        private CourseValidationResult ValidateCourseData(Course course, int rowNumber)
        {
            var result = new CourseValidationResult { IsValid = true };
            var rowPrefix = $"Row {rowNumber}:";

            // Required field validations
            if (string.IsNullOrWhiteSpace(course.CourseNo))
            {
                result.Errors.Add($"{rowPrefix} Course number is required");
                result.IsValid = false;
            }
            else if (course.CourseNo.Length > 50)
            {
                result.Errors.Add($"{rowPrefix} Course number cannot exceed 50 characters");
                result.IsValid = false;
            }

            if (string.IsNullOrWhiteSpace(course.MainDepartment))
            {
                result.Errors.Add($"{rowPrefix} Main department is required");
                result.IsValid = false;
            }
            else if (course.MainDepartment.Length > 100)
            {
                result.Errors.Add($"{rowPrefix} Main department cannot exceed 100 characters");
                result.IsValid = false;
            }

            if (string.IsNullOrWhiteSpace(course.Area))
            {
                result.Errors.Add($"{rowPrefix} Area is required");
                result.IsValid = false;
            }
            else if (course.Area.Length > 100)
            {
                result.Errors.Add($"{rowPrefix} Area cannot exceed 100 characters");
                result.IsValid = false;
            }

            if (string.IsNullOrWhiteSpace(course.Skill))
            {
                result.Errors.Add($"{rowPrefix} Skill is required");
                result.IsValid = false;
            }
            else if (course.Skill.Length > 100)
            {
                result.Errors.Add($"{rowPrefix} Skill cannot exceed 100 characters");
                result.IsValid = false;
            }

            if (string.IsNullOrWhiteSpace(course.Name))
            {
                result.Errors.Add($"{rowPrefix} Course name is required");
                result.IsValid = false;
            }
            else if (course.Name.Length > 200)
            {
                result.Errors.Add($"{rowPrefix} Course name cannot exceed 200 characters");
                result.IsValid = false;
            }

            // Optional field validations
            if (!string.IsNullOrWhiteSpace(course.Level) && course.Level.Length > 50)
            {
                result.Errors.Add($"{rowPrefix} Level cannot exceed 50 characters");
                result.IsValid = false;
            }

            if (!string.IsNullOrWhiteSpace(course.Link))
            {
                if (course.Link.Length > 500)
                {
                    result.Errors.Add($"{rowPrefix} Link cannot exceed 500 characters");
                    result.IsValid = false;
                }
                else if (!Uri.TryCreate(course.Link, UriKind.Absolute, out var uri) ||
                         (!uri.Scheme.Equals("http", StringComparison.OrdinalIgnoreCase) &&
                          !uri.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase)))
                {
                    result.Warnings.Add($"{rowPrefix} Link format may be invalid or not HTTP/HTTPS: {course.Link}");
                }
            }

            if (!string.IsNullOrWhiteSpace(course.CourseDivision) && course.CourseDivision.Length > 100)
            {
                result.Errors.Add($"{rowPrefix} Course division cannot exceed 100 characters");
                result.IsValid = false;
            }

            // Additional business validations
            if (!string.IsNullOrWhiteSpace(course.CourseNo))
            {
                // Check for invalid characters in course number
                if (course.CourseNo.Any(c => !char.IsLetterOrDigit(c) && c != '-' && c != '_'))
                {
                    result.Warnings.Add($"{rowPrefix} Course number contains special characters: {course.CourseNo}");
                }
            }

            return result;
        }

        public async Task<ApiResponse<List<Employee>>> GetAllEmployeesList()
        {
            ApiResponse<List<Employee>> oResponse = new();
            try
            {
                var result = await _repository.GetAllEmployeesList();
                oResponse.Data = result;
                return oResponse;
            }
            catch (Exception ex)
            {
                oResponse.Success = false;
                oResponse.Message = ex.Message;
                return oResponse;
                    }
       
        }
    }

}
