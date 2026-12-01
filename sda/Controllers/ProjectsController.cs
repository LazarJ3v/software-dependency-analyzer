using Microsoft.AspNetCore.Mvc;
using sda.DTOs;
using sda.Services;

namespace sda.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly ProjectService _projectService;
        private readonly ProjectGraphService _projectGraphService;
        
        public ProjectsController(
            ProjectService projectService,
            ProjectGraphService projectGraphService
        )
        {
            _projectService = projectService;
            _projectGraphService = projectGraphService;
        }
        [HttpPost]
        public async Task<IActionResult> PostProject
            ([FromBody] CreateProjectDto dto)
        {
            try
            {
                var project = await _projectService.CreateProject(dto);
                return Ok(project);
            }
            catch (Exception ex)
            {
                return BadRequest("[NODE CREATION!] Greska pri kreiranju projekta: " + ex.Message);
            }
        }

        [HttpGet("{name}")]
        public async Task<ActionResult> GetProject(string name)
        {
            try
            {
                var project = await _projectService.ReadProject(name);
                return Ok(project);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        public async Task<ActionResult> GetProjects([FromQuery] int skip, [FromQuery] int take)
        {
            try
            {
                var projects = await _projectService.ReadProjects(skip, take);
                return Ok(projects);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut]
        public async Task<ActionResult> PutProject([FromBody] CreateProjectDto dto)
        {
            try
            {
                var project = await _projectService.UpdateProject(dto);
                return Ok(project);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpDelete("{name}")]
        public async Task<ActionResult> DeleteProject(string name)
        {
            try
            {
                await _projectService.DeleteProject(name);
                return Ok("Brisanje uspesno."); // eventualno promeniti hardkodirani tekst
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        [HttpPost("graph")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult> PostGraph(IFormFile file, [FromForm] CreateProjectDto dto)
        {
            try
            {
                if (file is null || file.Length == 0)
                    return BadRequest("Fajl je obavezan.");

                using var reader = new StreamReader(file.OpenReadStream());

                await _projectGraphService.BuildGraph(dto, await reader.ReadToEndAsync());
                return Ok("Uspeh");
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}