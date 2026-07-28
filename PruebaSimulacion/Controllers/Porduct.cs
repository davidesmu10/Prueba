using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PruebaSimulacion.Interfaz;

namespace PruebaSimulacion.Controllers
{
    [ApiController]
    [Route("Productos")]
    public class Porduct : Controller
    {
        private readonly Iproduct _iproduct;

        public Porduct(Iproduct iproduct)
        {
            _iproduct = iproduct;
        }



        [HttpGet("Listar")]
        public async Task <IActionResult> Lista([FromQuery] Dtos.PropudctFilterDTO? DTOS)
        {

            try
            {
                var result = _iproduct.Listar(DTOS);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al listar los productos", error = ex.Message });


            }
        }


        [HttpPost("Crear")]
        public IActionResult Crear([FromBody] Dtos.CrearProdctoDto DTOS)
        {
            try
            {
                var result = _iproduct.Crear(DTOS);
                return Ok(new { message = "Producto creado correctamente", success = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al crear el producto", error = ex.Message });
            }

        }

        [HttpDelete("Eliminar/{Id}")]
        public IActionResult Eliminar(int Id)
        {
            try
            {
                var result = _iproduct.Eliminar(Id);
                return Ok(new { message = "Producto eliminado correctamente", success = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al eliminar el producto", error = ex.Message });
            }
        }

        [HttpPut("Actualizar")]
        public IActionResult Actualizar([FromBody] Dtos.ActualizarProductoDto DTOS)
        {
            try
            {
                var result = _iproduct.Actualizar(DTOS);
                return Ok(new { message = "Producto actualizado correctamente", success = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al actualizar el producto", error = ex.Message });
            }

        }






    }
}
