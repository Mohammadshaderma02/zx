using Microsoft.AspNetCore.Mvc;
using ZainEMPProtal.Models.KickOffMeeting;
using ZainEMPProtal.Services;

namespace ZainEMPProtal.KickOffMeetingController
{
    [ApiController]
    [Route("api/[controller]")]
    public class MeetingItemsController : ControllerBase
    {
        private readonly IMeetingItemRepository _repository;
        private readonly IRoadmapTeamRepository _teamRepository;
        private readonly ILogger<MeetingItemsController> _logger;

        public MeetingItemsController(
            IMeetingItemRepository repository,
            IRoadmapTeamRepository teamRepository,
            ILogger<MeetingItemsController> logger)
        {
            _repository = repository;
            _teamRepository = teamRepository;
            _logger = logger;
        }

        // GET: api/meetingitems
        [HttpGet ("GetAll")]
        public async Task<ActionResult<IEnumerable<MeetingItem>>> GetAll()
        {
            try
            {
                var items = await _repository.GetAllAsync();
                return Ok(items);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving meeting items");
                return StatusCode(500, "An error occurred while retrieving meeting items");
            }
        }

        // GET: api/meetingitems/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MeetingItem>> GetById(int id)
        {
            try
            {
                var item = await _repository.GetByIdAsync(id);
                if (item == null)
                {
                    return NotFound($"Meeting item with ID {id} not found");
                }
                return Ok(item);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving meeting item {id}");
                return StatusCode(500, "An error occurred while retrieving the meeting item");
            }
        }

        // GET: api/meetingitems/team/5
        [HttpGet("team/{roadmapTeamId}")]
        public async Task<ActionResult<IEnumerable<MeetingItem>>> GetByTeam(int roadmapTeamId)
        {
            try
            {
                var items = await _repository.GetByRoadmapTeamIdAsync(roadmapTeamId);
                return Ok(items);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving meeting items for team {roadmapTeamId}");
                return StatusCode(500, "An error occurred while retrieving meeting items");
            }
        }

        // POST: api/meetingitems
        [HttpPost("Create")]
        public async Task<ActionResult<MeetingItem>> Create([FromBody] CreateMeetingItemDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Verify team exists
                var team = await _teamRepository.GetByIdAsync(dto.RoadmapTeamId);
                if (team == null)
                {
                    return BadRequest($"Roadmap team with ID {dto.RoadmapTeamId} not found");
                }

                var item = new MeetingItem
                {
                    RoadmapTeamId = dto.RoadmapTeamId,
                    Title = dto.Title,
                    Description = dto.Description,
                    MeetingDate = dto.MeetingDate,
                    QATestingPerson = dto.QATestingPerson,
                    UploadedBy = dto.UploadedBy,
                    Status =0
                };

                var id = await _repository.CreateAsync(item);
                item.Id = id;

                var createdItem = await _repository.GetByIdAsync(id);
                return CreatedAtAction(nameof(GetById), new { id }, createdItem);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating meeting item");
                return StatusCode(500, "An error occurred while creating the meeting item");
            }
        }

        // PUT: api/meetingitems/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] UpdateMeetingItemDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var exists = await _repository.GetByIdAsync(id);
                if (exists == null)
                {
                    return NotFound($"Meeting item with ID {id} not found");
                }

                var item = new MeetingItem
                {
                    Id = id,
                    RoadmapTeamId = exists.RoadmapTeamId,
                    Title = dto.Title,
                    Description = dto.Description,
                    MeetingDate = dto.MeetingDate,
                    Status = dto.Status,
                    QATestingPerson = dto.QATestingPerson,
                    UploadedBy = exists.UploadedBy,
                    UploadedDate = exists.UploadedDate,
                    LastModifiedBy = dto.LastModifiedBy
                };

                var updated = await _repository.UpdateAsync(item);
                if (!updated)
                {
                    return StatusCode(500, "Failed to update meeting item");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating meeting item {id}");
                return StatusCode(500, "An error occurred while updating the meeting item");
            }
        }

        // DELETE: api/meetingitems/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var exists = await _repository.GetByIdAsync(id);
                if (exists == null)
                {
                    return NotFound($"Meeting item with ID {id} not found");
                }

                var deleted = await _repository.DeleteAsync(id);
                if (!deleted)
                {
                    return StatusCode(500, "Failed to delete meeting item");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting meeting item {id}");
                return StatusCode(500, "An error occurred while deleting the meeting item");
            }
        }
    }
}