using Microsoft.AspNetCore.Mvc;
using ProjectManagementSystem.Application.DTOs.ProjectManagement;
using ProjectManagementSystem.Application.Interfaces.IServices;

namespace ProjectManagementSystem.API.Controllers
{
    public class ProjectsController : BaseApiController
    {
        private readonly IProjectManagServiceManager _serviceManager;

        public ProjectsController(IProjectManagServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _serviceManager.ProjectService.GetAll(cancellationToken);

            if (!result.Succeeded)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _serviceManager.ProjectService.GetById(id, cancellationToken);

            if (!result.Succeeded)
                return NotFound(result);

            return Ok(result);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] ProjectDTO.ProjectCreateDTO dto, CancellationToken cancellationToken)
        {
            var result = await _serviceManager.ProjectService.Create(dto, cancellationToken);

            if (!result.Succeeded)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProjectDTO.ProjectUpdateDTO dto, CancellationToken cancellationToken)
        {
            var result = await _serviceManager.ProjectService.Update(id, dto, cancellationToken);

            if (!result.Succeeded)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await _serviceManager.ProjectService.Delete(id, cancellationToken);

            if (!result.Succeeded)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetTasksCount/{id}")]
        public async Task<IActionResult> GetTasksCount(int id, CancellationToken cancellationToken)
        {
            var result = await _serviceManager.ProjectService.GetTasksCount(id, cancellationToken);

            if (!result.Succeeded)
                return BadRequest(result);

            return Ok(result);
        }
    }
}