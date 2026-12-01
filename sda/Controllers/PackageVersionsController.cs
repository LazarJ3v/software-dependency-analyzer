using Microsoft.AspNetCore.Mvc;
using sda.DTOs;

namespace sda.Controllers
{
    [ApiController]
    [Route("api/controller")]
    public class PackageVersionsController : ControllerBase
    {
        public PackageVersionsController() { }
        [HttpPost]
        public async Task<IActionResult> PostPackageVerson
            ([FromBody] CreatePackageVersionDto dto)
        {
            try
            {
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest("[NODE CREATION!] Greska pri kreiranju verzije paketa: " + ex.Message);
            }
        }
    }
}