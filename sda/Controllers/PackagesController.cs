using Microsoft.AspNetCore.Mvc;
using sda.DTOs;
using sda.Services;

namespace sda.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PackagesController : ControllerBase
    {
        private readonly PackageService _packageService;
        public PackagesController(
            PackageService packageService
        )
        {
            _packageService = packageService;
        }

        [HttpPost]
        public async Task<IActionResult> PostPackage
            ([FromBody] CreatePackageDto dto)
        {
            try
            {
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest("[NODE CREATION!] Greska pri kreiranju paketa: " + ex.Message);
            }
        }

        [HttpGet]
        public async Task<ActionResult> ReadPackage([FromQuery] int skip, [FromQuery] int take)
        {
            try { return Ok(await _packageService.ReadPackages(skip, take)); }
            catch (Exception e) { return BadRequest(e.Message); }
        }
    }
}