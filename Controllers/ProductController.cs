using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IdentityApi.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductController : ControllerBase
    {
        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok("Funciona");
        }

        [Authorize]
        [HttpGet]
        public IActionResult GetProducts()
        {
            return Ok("Acceso permitido");
        }
    }
}