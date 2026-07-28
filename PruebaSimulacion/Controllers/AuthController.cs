using Microsoft.AspNetCore.Mvc;
using PruebaSimulacion.Dtos;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace PruebaSimulacion.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly HttpClient _http;

        public AuthController()
        {
            _http = new HttpClient();
        }

        //---------------------------------------------------------
        // 1. ENVIAR JSON (FromBody)
        //---------------------------------------------------------
        [HttpPost("LoginJson")]
        public async Task<IActionResult> LoginJson([FromBody] LoginDTOS login)
        {
            try
            {
                string json = JsonSerializer.Serialize(login);

                var contenido = new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json");

                HttpResponseMessage response =
                    await _http.PostAsync(
                        "https://localhost:44396/api/Login",
                        contenido);

                string respuesta =
                    await response.Content.ReadAsStringAsync();

                TokenResponseDto token =
                    JsonSerializer.Deserialize<TokenResponseDto>(respuesta);

                return Ok(token);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        //---------------------------------------------------------
        // 2. ENVIAR FORMULARIO (x-www-form-urlencoded)
        //---------------------------------------------------------
        [HttpPost("LoginFormulario")]
        public async Task<IActionResult> LoginFormulario([FromBody] LoginDTOS login)
        {
            try
            {
                var formulario = new Dictionary<string, string>()
                {
                    { "usuario", login.usuario },
                    { "password", login.password }
                };

                var contenido =
                    new FormUrlEncodedContent(formulario);

                HttpResponseMessage response =
                    await _http.PostAsync(
                        "https://localhost:44396/api/Login",
                        contenido);

                string respuesta =
                    await response.Content.ReadAsStringAsync();

                TokenResponseDto token =
                    JsonSerializer.Deserialize<TokenResponseDto>(respuesta);

                return Ok(token);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        //---------------------------------------------------------
        // 3. ENVIAR QUERY STRING
        //---------------------------------------------------------
        [HttpGet("ConsultarUsuario")]
        public async Task<IActionResult> ConsultarUsuario(
            [FromQuery] string usuario)
        {
            try
            {
                HttpResponseMessage response =
                    await _http.GetAsync(
                        $"https://localhost:44396/api/Usuario?usuario={usuario}");

                string respuesta =
                    await response.Content.ReadAsStringAsync();

                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        //---------------------------------------------------------
        // 4. ENVIAR PARÁMETRO EN LA RUTA
        //---------------------------------------------------------
        [HttpGet("Producto/{id}")]
        public async Task<IActionResult> ObtenerProducto(int id)
        {
            try
            {
                HttpResponseMessage response =
                    await _http.GetAsync(
                        $"https://localhost:44396/api/Producto/{id}");

                string respuesta =
                    await response.Content.ReadAsStringAsync();

                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        //---------------------------------------------------------
        // 5. ENVIAR TOKEN BEARER
        //---------------------------------------------------------
        [HttpGet("Productos")]
        public async Task<IActionResult> Productos()
        {
            try
            {
                string token =
                    "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9";

                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        token);

                HttpResponseMessage response =
                    await _http.GetAsync(
                        "https://localhost:44396/api/Productos");

                string respuesta =
                    await response.Content.ReadAsStringAsync();

                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        //---------------------------------------------------------
        // 6. ENVIAR JSON + TOKEN
        //---------------------------------------------------------
        [HttpPost("RegistrarVenta")]
        public async Task<IActionResult> RegistrarVenta(
            [FromBody] VentaDto venta)
        {
            try
            {
                string token =
                    "eyJhbGc.............";

                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        token);

                string json =
                    JsonSerializer.Serialize(venta);

                var contenido =
                    new StringContent(
                        json,
                        Encoding.UTF8,
                        "application/json");

                HttpResponseMessage response =
                    await _http.PostAsync(
                        "https://localhost:44396/api/Ventas",
                        contenido);

                string respuesta =
                    await response.Content.ReadAsStringAsync();

                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        //---------------------------------------------------------
        // 7. ENVIAR ARCHIVO (multipart/form-data)
        //---------------------------------------------------------
        [HttpPost("SubirArchivo")]
        public async Task<IActionResult> SubirArchivo(IFormFile archivo)
        {
            try
            {
                var form =
                    new MultipartFormDataContent();

                var stream =
                    archivo.OpenReadStream();

                form.Add(
                    new StreamContent(stream),
                    "archivo",
                    archivo.FileName);

                HttpResponseMessage response =
                    await _http.PostAsync(
                        "https://localhost:44396/api/Archivos",
                        form);

                string respuesta =
                    await response.Content.ReadAsStringAsync();

                return Ok(respuesta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}