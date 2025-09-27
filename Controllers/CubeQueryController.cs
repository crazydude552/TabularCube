using Microsoft.AspNetCore.Mvc;
using TabularCube.Models;
using TabularCube.Services;

namespace TabularCube.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CubeQueryController : ControllerBase
    {
        private readonly CubeQueryService _service;

        public CubeQueryController()
        {
            _service = new CubeQueryService();
        }

        [HttpGet("json")]
        public IActionResult RunQueryAsJson([FromQuery] string query, [FromQuery] string server)
        {
            var request = new DaxQueryRequest { Query = query, Server = server };
            var result = _service.RunQuery(request);
            return Ok(result);
        }

        [HttpGet("csv")]
        public IActionResult RunQueryAsCsv([FromQuery] string query, [FromQuery] string server)
        {
            var request = new DaxQueryRequest { Query = query, Server = server };
            var result = _service.RunQuery(request);
            var csv = _service.ConvertToCsv(result);
            return Content(csv, "text/csv");
        }

        [HttpGet("projects")]
        public IActionResult GetEmployeeProjects([FromQuery] string employeeId, [FromQuery] string server)
        {
            var queryPath = Path.Combine(Directory.GetCurrentDirectory(), "DaxQueries", "EmployeeProjects.dax");
            var query = _service.LoadDaxQuery(queryPath, employeeId);

            var request = new DaxQueryRequest { Query = query, Server = server };
            var result = _service.RunQuery(request);
            return Ok(result);
        }

    }
}
