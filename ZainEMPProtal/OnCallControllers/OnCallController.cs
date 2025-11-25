
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZainEMPProtal.Models.OnCall;
using ZainEMPProtal.Models;
using ZainEMPProtal.Services;

namespace ZainEMPProtal.OnCallControllers
{
    /// <summary>
    /// API Controller for managing on-call team numbers
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class OnCallController : ControllerBase
    {
        private readonly IOnCallService _onCallService;
        private readonly ILogger<OnCallController> _logger;

        public OnCallController(IOnCallService onCallService, ILogger<OnCallController> logger)
        {
            _onCallService = onCallService ?? throw new ArgumentNullException(nameof(onCallService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Get current on-call number for a specific MSISDN
        /// </summary>
        /// <param name="msisdn">Mobile number (MSISDN)</param>
        /// <returns>Current on-call number information</returns>
        /// <response code="200">Returns the current on-call number</response>
        /// <response code="400">If the MSISDN format is invalid</response>
        /// <response code="404">If no on-call number found</response>
        /// <response code="500">If an internal server error occurs</response>
        [HttpGet("current/{msisdn}")]
        [ProducesResponseType(typeof(ServiceResponse<OnCallNumberResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ServiceResponse<OnCallNumberResponse>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ServiceResponse<OnCallNumberResponse>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ServiceResponse<OnCallNumberResponse>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ServiceResponse<OnCallNumberResponse>>> GetCurrentOnCallNumber(string msisdn)
        {
            try
            {
                _logger.LogInformation("GET /api/oncall/current/{MSISDN} - Request received", msisdn);

                var result = await _onCallService.GetCurrentOnCallNumberAsync(msisdn);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to get on-call number for MSISDN: {MSISDN}, Status: {Status}",
                        msisdn, result.StatusCode);
                    return StatusCode(result.StatusCode, result);
                }

                _logger.LogInformation("Successfully retrieved on-call number for MSISDN: {MSISDN}", msisdn);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in GetCurrentOnCallNumber for MSISDN: {MSISDN}", msisdn);
                return StatusCode(500, new ServiceResponse<OnCallNumberResponse>
                {
                    IsSuccess = false,
                    ErrorMessage = "An unexpected error occurred",
                    ErrorMessageAr = "حدث خطأ غير متوقع",
                    StatusCode = 500,
                    Data = null
                });
            }
        }

        /// <summary>
        /// Update on-call number for a MSISDN
        /// </summary>
        /// <param name="request">Update request containing MSISDN and new on-call number</param>
        /// <returns>Success status of the update operation</returns>
        /// <response code="200">On-call number updated successfully</response>
        /// <response code="400">If the request data is invalid</response>
        /// <response code="500">If an internal server error occurs</response>
        [HttpPut("update")]
        [ProducesResponseType(typeof(ServiceResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ServiceResponse<bool>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ServiceResponse<bool>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ServiceResponse<bool>>> UpdateOnCallNumber([FromBody] UpdateOnCallNumberRequest request)
        {
            try
            {
                _logger.LogInformation("PUT /api/oncall/update - Request received for MSISDN: {MSISDN}",
                    request?.MSISDN);

                if (request == null)
                {
                    _logger.LogWarning("Update request is null");
                    return BadRequest(new ServiceResponse<bool>
                    {
                        IsSuccess = false,
                        ErrorMessage = "Request body is required",
                        ErrorMessageAr = "نص الطلب مطلوب",
                        StatusCode = 400,
                        Data = false
                    });
                }

                // Set UpdatedBy from authenticated user
                if (string.IsNullOrWhiteSpace(request.UpdatedBy))
                {
                    request.UpdatedBy = User?.Identity?.Name ?? "SYSTEM";
                }

                var result = await _onCallService.UpdateOnCallNumberAsync(request);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to update on-call number for MSISDN: {MSISDN}, Status: {Status}",
                        request.MSISDN, result.StatusCode);
                    return StatusCode(result.StatusCode, result);
                }

                _logger.LogInformation("Successfully updated on-call number for MSISDN: {MSISDN}", request.MSISDN);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in UpdateOnCallNumber for MSISDN: {MSISDN}",
                    request?.MSISDN);
                return StatusCode(500, new ServiceResponse<bool>
                {
                    IsSuccess = false,
                    ErrorMessage = "An unexpected error occurred",
                    ErrorMessageAr = "حدث خطأ غير متوقع",
                    StatusCode = 500,
                    Data = false
                });
            }
        }

        /// <summary>
        /// Get history of on-call number changes for a MSISDN
        /// </summary>
        /// <param name="msisdn">Mobile number (MSISDN)</param>
        /// <param name="limit">Maximum number of history records to return (default: 10, max: 100)</param>
        /// <returns>List of on-call number change history</returns>
        /// <response code="200">Returns the on-call number history</response>
        /// <response code="400">If the MSISDN format is invalid</response>
        /// <response code="500">If an internal server error occurs</response>
        [HttpGet("history/{msisdn}")]
        [ProducesResponseType(typeof(ServiceResponse<List<OnCallHistory>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ServiceResponse<List<OnCallHistory>>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ServiceResponse<List<OnCallHistory>>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ServiceResponse<List<OnCallHistory>>>> GetOnCallHistory(
            string msisdn,
            [FromQuery] int limit = 10)
        {
            try
            {
                _logger.LogInformation("GET /api/oncall/history/{MSISDN} - Request received, Limit: {Limit}",
                    msisdn, limit);

                var result = await _onCallService.GetOnCallHistoryAsync(msisdn, limit);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to get history for MSISDN: {MSISDN}, Status: {Status}",
                        msisdn, result.StatusCode);
                    return StatusCode(result.StatusCode, result);
                }

                _logger.LogInformation("Successfully retrieved {Count} history records for MSISDN: {MSISDN}",
                    result.Data?.Count ?? 0, msisdn);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in GetOnCallHistory for MSISDN: {MSISDN}", msisdn);
                return StatusCode(500, new ServiceResponse<List<OnCallHistory>>
                {
                    IsSuccess = false,
                    ErrorMessage = "An unexpected error occurred",
                    ErrorMessageAr = "حدث خطأ غير متوقع",
                    StatusCode = 500,
                    Data = new List<OnCallHistory>()
                });
            }
        }

        /// <summary>
        /// Get all on-call team members with their current on-call numbers
        /// </summary>
        /// <returns>List of all on-call team members</returns>
        /// <response code="200">Returns the list of team members</response>
        /// <response code="500">If an internal server error occurs</response>
        [HttpGet("team")]
        [ProducesResponseType(typeof(ServiceResponse<List<OnCallTeamMember>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ServiceResponse<List<OnCallTeamMember>>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ServiceResponse<List<OnCallTeamMember>>>> GetAllTeamMembers()
        {
            try
            {
                _logger.LogInformation("GET /api/oncall/team - Request received");

                var result = await _onCallService.GetAllOnCallTeamMembersAsync();

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to get team members, Status: {Status}", result.StatusCode);
                    return StatusCode(result.StatusCode, result);
                }

                _logger.LogInformation("Successfully retrieved {Count} team members", result.Data?.Count ?? 0);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in GetAllTeamMembers");
                return StatusCode(500, new ServiceResponse<List<OnCallTeamMember>>
                {
                    IsSuccess = false,
                    ErrorMessage = "An unexpected error occurred",
                    ErrorMessageAr = "حدث خطأ غير متوقع",
                    StatusCode = 500,
                    Data = new List<OnCallTeamMember>()
                });
            }
        }

        /// <summary>
        /// Validate MSISDN and get current on-call number (combined operation)
        /// </summary>
        /// <param name="request">Request containing MSISDN to validate</param>
        /// <returns>Validation result with on-call number if exists</returns>
        /// <response code="200">MSISDN is valid and on-call number retrieved</response>
        /// <response code="400">If the MSISDN format is invalid</response>
        /// <response code="404">If no on-call number found</response>
        /// <response code="500">If an internal server error occurs</response>
        [HttpPost("validate")]
        [ProducesResponseType(typeof(ServiceResponse<OnCallNumberResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ServiceResponse<OnCallNumberResponse>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ServiceResponse<OnCallNumberResponse>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ServiceResponse<OnCallNumberResponse>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ServiceResponse<OnCallNumberResponse>>> ValidateAndGetOnCallNumber(
            [FromBody] GetOnCallNumberRequest request)
        {
            try
            {
                _logger.LogInformation("POST /api/oncall/validate - Request received for MSISDN: {MSISDN}",
                    request?.MSISDN);

                if (request == null || string.IsNullOrWhiteSpace(request.MSISDN))
                {
                    _logger.LogWarning("Validation request is null or MSISDN is empty");
                    return BadRequest(new ServiceResponse<OnCallNumberResponse>
                    {
                        IsSuccess = false,
                        ErrorMessage = "MSISDN is required",
                        ErrorMessageAr = "رقم الهاتف مطلوب",
                        StatusCode = 400,
                        Data = null
                    });
                }

                var result = await _onCallService.ValidateAndGetOnCallNumberAsync(request.MSISDN);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Validation failed for MSISDN: {MSISDN}, Status: {Status}",
                        request.MSISDN, result.StatusCode);
                    return StatusCode(result.StatusCode, result);
                }

                _logger.LogInformation("Successfully validated and retrieved on-call number for MSISDN: {MSISDN}",
                    request.MSISDN);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in ValidateAndGetOnCallNumber for MSISDN: {MSISDN}",
                    request?.MSISDN);
                return StatusCode(500, new ServiceResponse<OnCallNumberResponse>
                {
                    IsSuccess = false,
                    ErrorMessage = "An unexpected error occurred",
                    ErrorMessageAr = "حدث خطأ غير متوقع",
                    StatusCode = 500,
                    Data = null
                });
            }
        }

        /// <summary>
        /// Health check endpoint for OnCall API
        /// </summary>
        /// <returns>Health status</returns>
        /// <response code="200">API is healthy</response>
        [HttpGet("health")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        public ActionResult GetHealth()
        {
            _logger.LogInformation("Health check requested for OnCall API");
            return Ok(new
            {
                Status = "Healthy",
                Timestamp = DateTime.UtcNow,
                Version = "1.0.0",
                Service = "OnCall Management API",
                Message = "OnCall API is running"
            });
        }
    }
}
