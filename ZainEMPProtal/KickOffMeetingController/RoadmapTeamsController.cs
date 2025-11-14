using Microsoft.AspNetCore.Mvc;
using ZainEMPProtal.Models.KickOffMeeting;
using ZainEMPProtal.Services;

namespace ZainEMPProtal.KickOffMeetingController
{

    [ApiController]
    [Route("api/[controller]")]
    public class RoadmapTeamsController : ControllerBase
    {
        private readonly IRoadmapTeamRepository _repository;
        private readonly ILogger<RoadmapTeamsController> _logger;

        public RoadmapTeamsController(IRoadmapTeamRepository repository, ILogger<RoadmapTeamsController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        // GET: api/roadmapteams
        [HttpGet ("GetAllRoadmap")]
        public async Task<ActionResult<IEnumerable<RoadmapTeam>>> GetAll()
        {
            try
            {
                var teams = await _repository.GetAllAsync();
                return Ok(teams);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving roadmap teams");
                return StatusCode(500, "An error occurred while retrieving roadmap teams");
            }
        }

        // GET: api/roadmapteams/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RoadmapTeam>> GetById(int id)
        {
            try
            {
                var team = await _repository.GetByIdAsync(id);
                if (team == null)
                {
                    return NotFound($"Roadmap team with ID {id} not found");
                }
                return Ok(team);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error retrieving roadmap team {id}");
                return StatusCode(500, "An error occurred while retrieving the roadmap team");
            }
        }

        // POST: api/roadmapteams
        [HttpPost("CreateRoadmap")]
        public async Task<ActionResult<RoadmapTeam>> Create([FromBody] RoadmapTeam team)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var id = await _repository.CreateAsync(team);
                team.Id = id;

                return CreatedAtAction(nameof(GetById), new { id }, team);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating roadmap team");
                return StatusCode(500, "An error occurred while creating the roadmap team");
            }
        }

        // PUT: api/roadmapteams/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] RoadmapTeam team)
        {
            try
            {
                if (id != team.Id)
                {
                    return BadRequest("ID mismatch");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var exists = await _repository.GetByIdAsync(id);
                if (exists == null)
                {
                    return NotFound($"Roadmap team with ID {id} not found");
                }

                var updated = await _repository.UpdateAsync(team);
                if (!updated)
                {
                    return StatusCode(500, "Failed to update roadmap team");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating roadmap team {id}");
                return StatusCode(500, "An error occurred while updating the roadmap team");
            }
        }

        // DELETE: api/roadmapteams/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var exists = await _repository.GetByIdAsync(id);
                if (exists == null)
                {
                    return NotFound($"Roadmap team with ID {id} not found");
                }

                var deleted = await _repository.DeleteAsync(id);
                if (!deleted)
                {
                    return StatusCode(500, "Failed to delete roadmap team");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting roadmap team {id}");
                return StatusCode(500, "An error occurred while deleting the roadmap team");
            }
        }
    }
}