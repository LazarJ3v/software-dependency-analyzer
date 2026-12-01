using Microsoft.AspNetCore.Mvc;
using sda.Services;

namespace sda.Controllers
{
    [ApiController]
    [Route("dev")]
    public class DevController : ControllerBase
    {
        public DevController() { }
        
        [HttpPost("api/[controller]")]
        public async Task<ActionResult> TestParse(IFormFile file)
        {
            try
            {
                if (file is null || file.Length == 0)
                    return BadRequest("Fajl je obavezan.");

                using var reader = new StreamReader(file.OpenReadStream());
                var packages = PackageLockParser.TryParse(await reader.ReadToEndAsync());
                var graph = PackageLockParser.BuildGraph(packages);

                //return Content(packages.GetRawText(), "application/json");
                return Ok(graph);
            }
            catch (ArgumentException e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}