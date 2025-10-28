using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ToDoList.Domain.Models;

namespace ToDoList.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterController : ControllerBase
    {
        public IActionResult GetResponse<T>(ResponseModel<T> response)
        {
            if (response.Errors.Any())
                return BadRequest(response);
            return Ok(response);
        }
    }
}
