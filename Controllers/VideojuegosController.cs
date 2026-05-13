using Microsoft.AspNetCore.Mvc;
using ApiVideojuegos.Models;
using ApiVideojuegos.Service;

namespace ApiVideojuegos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VideojuegosController : ControllerBase
    {
        private readonly IVideojuegoService _service;

        public VideojuegosController(IVideojuegoService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<List<Videojuego>> Get()
        {
            return Ok(_service.ObtenerTodos());
        }

        [HttpGet("{id}")]
        public ActionResult<Videojuego> GetById(int id)
        {
            var videojuego = _service.ObtenerPorId(id);

            if (videojuego == null)
            {
                return NotFound("Videojuego no encontrado");
            }

            return Ok(videojuego);
        }

        [HttpPost]
        public ActionResult Post([FromBody] Videojuego videojuego)
        {
            _service.Agregar(videojuego);

            return Ok(new
            {
                mensaje = "Videojuego agregado correctamente",
                data = videojuego
            });
        }

        // PUT
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] Videojuego videojuegoActualizado)
        {
            var actualizado = _service.Actualizar(id, videojuegoActualizado);

            if (!actualizado)
            {
                return NotFound("Videojuego no encontrado");
            }

            return Ok(new
            {
                mensaje = "Videojuego actualizado correctamente"
            });
        }

       
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var eliminado = _service.Eliminar(id);

            if (!eliminado)
            {
                return NotFound("Videojuego no encontrado");
            }

            return Ok(new
            {
                mensaje = "Videojuego eliminado correctamente"
            });
        }
    }
}