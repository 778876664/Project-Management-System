using Microsoft.AspNetCore.Mvc;

namespace ProjectManagementSystem.API.Controllers
{
    [Route("api/v1/project-management/[controller]")]
    [ApiController]
    public abstract class BaseApiController : ControllerBase
    {
    }
}