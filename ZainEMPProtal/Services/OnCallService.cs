using ZainEMPProtal.Models.OnCall;
using ZainEMPProtal.Models;

namespace ZainEMPProtal.Services
{
    public interface IOnCallService
    {
        Task<ServiceResponse<OnCallNumberResponse>> GetCurrentOnCallNumberAsync(string msisdn);
        Task<ServiceResponse<bool>> UpdateOnCallNumberAsync(UpdateOnCallNumberRequest request);
        Task<ServiceResponse<List<OnCallHistory>>> GetOnCallHistoryAsync(string msisdn, int limit = 10);
        Task<ServiceResponse<List<OnCallTeamMember>>> GetAllOnCallTeamMembersAsync();
        Task<ServiceResponse<OnCallNumberResponse>> ValidateAndGetOnCallNumberAsync(string msisdn);
    }

    public class OnCallService : IOnCallService
    {
        private readonly IOnCallRepository _repository;
        private readonly ILogger<OnCallService> _logger;

        public OnCallService(IOnCallRepository repository, ILogger<OnCallService> logger)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Get current on-call number for a MSISDN
        /// </summary>
        public async Task<ServiceResponse<OnCallNumberResponse>> GetCurrentOnCallNumberAsync(string msisdn)
        {
            try
            {
                _logger.LogInformation("Getting current on-call number for MSISDN: {MSISDN}", msisdn);

                // Validate MSISDN
                if (string.IsNullOrWhiteSpace(msisdn))
                {
                    _logger.LogWarning("Invalid MSISDN provided: empty or null");
                    return new ServiceResponse<OnCallNumberResponse>
                    {
                        IsSuccess = false,
                        ErrorMessage = "MSISDN is required",
                        ErrorMessageAr = "رقم الهاتف مطلوب",
                        StatusCode = 400,
                        Data = null
                    };
                }

                // Clean MSISDN
                msisdn = CleanMSISDN(msisdn);

                // Validate MSISDN format
                if (!IsValidMSISDN(msisdn))
                {
                    _logger.LogWarning("Invalid MSISDN format: {MSISDN}", msisdn);
                    return new ServiceResponse<OnCallNumberResponse>
                    {
                        IsSuccess = false,
                        ErrorMessage = "Invalid MSISDN format",
                        ErrorMessageAr = "تنسيق رقم الهاتف غير صحيح",
                        StatusCode = 400,
                        Data = null
                    };
                }

                var result = await _repository.GetCurrentOnCallNumberAsync(msisdn);

                if (result == null)
                {
                    _logger.LogWarning("No on-call number found for MSISDN: {MSISDN}", msisdn);
                    return new ServiceResponse<OnCallNumberResponse>
                    {
                        IsSuccess = false,
                        ErrorMessage = "No on-call number found for this MSISDN",
                        ErrorMessageAr = "لم يتم العثور على رقم الاتصال لهذا الرقم",
                        StatusCode = 404,
                        Data = null
                    };
                }

                _logger.LogInformation("Successfully retrieved on-call number for MSISDN: {MSISDN}", msisdn);

                return new ServiceResponse<OnCallNumberResponse>
                {
                    IsSuccess = true,
                    ErrorMessage = "On-call number retrieved successfully",
                    ErrorMessageAr = "تم استرجاع رقم الاتصال بنجاح",
                    StatusCode = 200,
                    Data = result
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting on-call number for MSISDN: {MSISDN}", msisdn);
                return new ServiceResponse<OnCallNumberResponse>
                {
                    IsSuccess = false,
                    ErrorMessage = "An error occurred while retrieving on-call number",
                    ErrorMessageAr = "حدث خطأ أثناء استرجاع رقم الاتصال",
                    StatusCode = 500,
                    Data = null
                };
            }
        }

        /// <summary>
        /// Update on-call number
        /// </summary>
        public async Task<ServiceResponse<bool>> UpdateOnCallNumberAsync(UpdateOnCallNumberRequest request)
        {
            try
            {
                _logger.LogInformation("Updating on-call number for MSISDN: {MSISDN} to {NewNumber}",
                    request?.MSISDN, request?.NewOnCallNumber);

                // Validate request
                if (request == null)
                {
                    return new ServiceResponse<bool>
                    {
                        IsSuccess = false,
                        ErrorMessage = "Request cannot be null",
                        ErrorMessageAr = "الطلب لا يمكن أن يكون فارغاً",
                        StatusCode = 400,
                        Data = false
                    };
                }

                // Validate MSISDN
                if (string.IsNullOrWhiteSpace(request.MSISDN))
                {
                    return new ServiceResponse<bool>
                    {
                        IsSuccess = false,
                        ErrorMessage = "MSISDN is required",
                        ErrorMessageAr = "رقم الهاتف مطلوب",
                        StatusCode = 400,
                        Data = false
                    };
                }

                // Validate new on-call number
                if (string.IsNullOrWhiteSpace(request.NewOnCallNumber))
                {
                    return new ServiceResponse<bool>
                    {
                        IsSuccess = false,
                        ErrorMessage = "New on-call number is required",
                        ErrorMessageAr = "رقم الاتصال الجديد مطلوب",
                        StatusCode = 400,
                        Data = false
                    };
                }

                // Clean numbers
                request.MSISDN = CleanMSISDN(request.MSISDN);
                request.NewOnCallNumber = CleanMSISDN(request.NewOnCallNumber);

                // Validate formats
                if (!IsValidMSISDN(request.MSISDN))
                {
                    return new ServiceResponse<bool>
                    {
                        IsSuccess = false,
                        ErrorMessage = "Invalid MSISDN format",
                        ErrorMessageAr = "تنسيق رقم الهاتف غير صحيح",
                        StatusCode = 400,
                        Data = false
                    };
                }

                if (!IsValidMSISDN(request.NewOnCallNumber))
                {
                    return new ServiceResponse<bool>
                    {
                        IsSuccess = false,
                        ErrorMessage = "Invalid new on-call number format",
                        ErrorMessageAr = "تنسيق رقم الاتصال الجديد غير صحيح",
                        StatusCode = 400,
                        Data = false
                    };
                }

                // Validate updated by
                if (string.IsNullOrWhiteSpace(request.UpdatedBy))
                {
                    request.UpdatedBy = "SYSTEM";
                }

                // Check if current on-call number exists
                var currentNumber = await _repository.GetCurrentOnCallNumberAsync(request.MSISDN);
                if (currentNumber != null && currentNumber.OnCallNumber == request.NewOnCallNumber)
                {
                    _logger.LogWarning("New on-call number is same as current number for MSISDN: {MSISDN}",
                        request.MSISDN);
                    return new ServiceResponse<bool>
                    {
                        IsSuccess = false,
                        ErrorMessage = "New on-call number is same as current number",
                        ErrorMessageAr = "رقم الاتصال الجديد مطابق للرقم الحالي",
                        StatusCode = 400,
                        Data = false
                    };
                }

                // Update on-call number
                var success = await _repository.UpdateOnCallNumberAsync(
                    request.MSISDN,
                    request.NewOnCallNumber,
                    request.UpdatedBy);

                if (!success)
                {
                    _logger.LogError("Failed to update on-call number for MSISDN: {MSISDN}", request.MSISDN);
                    return new ServiceResponse<bool>
                    {
                        IsSuccess = false,
                        ErrorMessage = "Failed to update on-call number",
                        ErrorMessageAr = "فشل تحديث رقم الاتصال",
                        StatusCode = 500,
                        Data = false
                    };
                }

                _logger.LogInformation("Successfully updated on-call number for MSISDN: {MSISDN}", request.MSISDN);

                return new ServiceResponse<bool>
                {
                    IsSuccess = true,
                    ErrorMessage = "On-call number updated successfully",
                    ErrorMessageAr = "تم تحديث رقم الاتصال بنجاح",
                    StatusCode = 200,
                    Data = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating on-call number for MSISDN: {MSISDN}", request?.MSISDN);
                return new ServiceResponse<bool>
                {
                    IsSuccess = false,
                    ErrorMessage = "An error occurred while updating on-call number",
                    ErrorMessageAr = "حدث خطأ أثناء تحديث رقم الاتصال",
                    StatusCode = 500,
                    Data = false
                };
            }
        }

        /// <summary>
        /// Get on-call history for a MSISDN
        /// </summary>
        public async Task<ServiceResponse<List<OnCallHistory>>> GetOnCallHistoryAsync(string msisdn, int limit = 10)
        {
            try
            {
                _logger.LogInformation("Getting on-call history for MSISDN: {MSISDN}, Limit: {Limit}", msisdn, limit);

                // Validate MSISDN
                if (string.IsNullOrWhiteSpace(msisdn))
                {
                    return new ServiceResponse<List<OnCallHistory>>
                    {
                        IsSuccess = false,
                        ErrorMessage = "MSISDN is required",
                        ErrorMessageAr = "رقم الهاتف مطلوب",
                        StatusCode = 400,
                        Data = new List<OnCallHistory>()
                    };
                }

                // Clean and validate
                msisdn = CleanMSISDN(msisdn);
                if (!IsValidMSISDN(msisdn))
                {
                    return new ServiceResponse<List<OnCallHistory>>
                    {
                        IsSuccess = false,
                        ErrorMessage = "Invalid MSISDN format",
                        ErrorMessageAr = "تنسيق رقم الهاتف غير صحيح",
                        StatusCode = 400,
                        Data = new List<OnCallHistory>()
                    };
                }

                // Validate limit
                if (limit < 1 || limit > 100)
                {
                    limit = 10;
                }

                var history = await _repository.GetOnCallHistoryAsync(msisdn, limit);

                _logger.LogInformation("Successfully retrieved {Count} history records for MSISDN: {MSISDN}",
                    history.Count, msisdn);

                return new ServiceResponse<List<OnCallHistory>>
                {
                    IsSuccess = true,
                    ErrorMessage = $"Retrieved {history.Count} history records",
                    ErrorMessageAr = $"تم استرجاع {history.Count} سجل تاريخي",
                    StatusCode = 200,
                    Data = history
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting on-call history for MSISDN: {MSISDN}", msisdn);
                return new ServiceResponse<List<OnCallHistory>>
                {
                    IsSuccess = false,
                    ErrorMessage = "An error occurred while retrieving history",
                    ErrorMessageAr = "حدث خطأ أثناء استرجاع السجل التاريخي",
                    StatusCode = 500,
                    Data = new List<OnCallHistory>()
                };
            }
        }

        /// <summary>
        /// Get all on-call team members
        /// </summary>
        public async Task<ServiceResponse<List<OnCallTeamMember>>> GetAllOnCallTeamMembersAsync()
        {
            try
            {
                _logger.LogInformation("Getting all on-call team members");

                var teamMembers = await _repository.GetAllOnCallTeamMembersAsync();

                _logger.LogInformation("Successfully retrieved {Count} team members", teamMembers.Count);

                return new ServiceResponse<List<OnCallTeamMember>>
                {
                    IsSuccess = true,
                    ErrorMessage = $"Retrieved {teamMembers.Count} team members",
                    ErrorMessageAr = $"تم استرجاع {teamMembers.Count} عضو فريق",
                    StatusCode = 200,
                    Data = teamMembers
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all on-call team members");
                return new ServiceResponse<List<OnCallTeamMember>>
                {
                    IsSuccess = false,
                    ErrorMessage = "An error occurred while retrieving team members",
                    ErrorMessageAr = "حدث خطأ أثناء استرجاع أعضاء الفريق",
                    StatusCode = 500,
                    Data = new List<OnCallTeamMember>()
                };
            }
        }

        /// <summary>
        /// Validate and get on-call number (combined operation)
        /// </summary>
        public async Task<ServiceResponse<OnCallNumberResponse>> ValidateAndGetOnCallNumberAsync(string msisdn)
        {
            return await GetCurrentOnCallNumberAsync(msisdn);
        }

        /// <summary>
        /// Clean MSISDN by removing spaces and special characters
        /// </summary>
        private string CleanMSISDN(string msisdn)
        {
            if (string.IsNullOrEmpty(msisdn))
                return msisdn;

            return msisdn.Trim().Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");
        }

        /// <summary>
        /// Validate MSISDN format
        /// </summary>
        private bool IsValidMSISDN(string msisdn)
        {
            if (string.IsNullOrWhiteSpace(msisdn))
                return false;

            // Check if all characters are digits
            if (!msisdn.All(char.IsDigit))
                return false;

            // Check length (Jordanian numbers)
            // 07XXXXXXXX (10 digits) or 9627XXXXXXXX (12 digits)
            if (msisdn.Length != 10 && msisdn.Length != 12)
                return false;

            // Check if starts with valid prefix
            if (msisdn.StartsWith("079") || msisdn.StartsWith("070") ||
                msisdn.StartsWith("019") || msisdn.StartsWith("0419") ||
                msisdn.StartsWith("9627"))
            {
                return true;
            }

            return false;
        }
    }
}
