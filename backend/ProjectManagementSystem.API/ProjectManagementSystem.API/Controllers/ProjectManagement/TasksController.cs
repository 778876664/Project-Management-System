using Microsoft.AspNetCore.Mvc;
using ProjectManagementSystem.Application.DTOs.ProjectManagement;
using ProjectManagementSystem.Application.Interfaces.IServices;

namespace ProjectManagementSystem.API.Controllers
{
    public class TasksController : BaseApiController
    {
        private readonly IProjectManagServiceManager _serviceManager;

        public TasksController(IProjectManagServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _serviceManager.TaskService.GetAll(cancellationToken);

            if (!result.Succeeded)
                return BadRequest(result);

            return Ok(result);
        }


        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _serviceManager.TaskService.GetById(id, cancellationToken);

            if (!result.Succeeded)
                return NotFound(result);

            return Ok(result);
        }


        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] TaskCreateDTO dto, CancellationToken cancellationToken)
        {
            var result = await _serviceManager.TaskService.Create(dto, cancellationToken);

            if (!result.Succeeded)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TaskUpdateDTO dto, CancellationToken cancellationToken)
        {
            var result = await _serviceManager.TaskService.Update(id, dto, cancellationToken);

            if (!result.Succeeded)
                return BadRequest(result);

            return Ok(result);
        }


        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var result = await _serviceManager.TaskService.Delete(id, cancellationToken);

            if (!result.Succeeded)
                return BadRequest(result);

            return Ok(result);
        }


        [HttpGet("GetByProjectId/{projectId}")]
        public async Task<IActionResult> GetByProjectId(int projectId, CancellationToken cancellationToken)
        {
            var result = await _serviceManager.TaskService.GetByProjectId(projectId, cancellationToken);

            if (!result.Succeeded)
                return NotFound(result);

            return Ok(result);
        }
    }
}