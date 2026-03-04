using Microsoft.AspNetCore.Mvc;
using SheylyMichellTurcios_20231930170_Unidad2.AppServices;
using SheylyMichellTurcios_20231930170_Unidad2.Models;

namespace SheylyMichellTurcios_20231930170_Unidad2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoController : ControllerBase
    {
        private readonly ProductoAppService _appService;

        public ProductoController()
        {
            _appService = new ProductoAppService();
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_appService.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var producto = _appService.GetById(id);

            if (producto == null)
                return NotFound();

            return Ok(producto);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Producto producto)
        {
            if (!_appService.Add(producto))
                return BadRequest("Datos inválidos");

            return Ok("Producto agregado");
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Producto producto)
        {
            if (!_appService.Update(id, producto))
                return NotFound("No encontrado o datos inválidos");

            return Ok("Producto actualizado");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (!_appService.Delete(id))
                return NotFound("Producto no encontrado");

            return Ok("Producto eliminado");
        }
    }
}