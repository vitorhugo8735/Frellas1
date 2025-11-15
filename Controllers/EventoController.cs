using Frellas1.Services;
using Microsoft.AspNetCore.Mvc;
using Frellas1.Models;
using Frellas1.DTOs;

namespace Frellas1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventoController : ControllerBase
    {
        private readonly IEventoService _eventoService;

        public EventoController(IEventoService eventoService)
        {
            _eventoService = eventoService;
        }


        //Metodo para criar evento
        [HttpPost]
        public async Task<IActionResult> CreateEvento([FromBody] CreateEventoRequest evento)
        {
            if (evento == null)
            {
                return BadRequest("Evento is null.");
            }

            try
            {
                var createdEvento = await _eventoService.CreateEventoAsync(evento);
                return CreatedAtAction(nameof(GetEventoById), new { id = createdEvento.id_evento }, createdEvento);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //Metodo para buscar evento por ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEventoById(int id)
        {
            var evento = await _eventoService.GetEventoByIdAsync(id);
            if (evento == null)
            {
                return NotFound();
            }
            return Ok(evento);
        }

        //Metodo para buscar todos os eventos
        [HttpGet]
        public async Task<IActionResult> GetAllEventos()
        {
            var eventos = await _eventoService.GetAllEventosAsync();
            return Ok(eventos);
        }

        //Metodo para atualizar evento por ID
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateEvento(int id, [FromBody] UpdateEventoRequest evento)
        {
            if (evento == null)
            {
                return BadRequest("Evento is null.");
            }

            var updated = await _eventoService.UpdateEventoAsync(id, evento);
            if (!updated)
            {
                return NotFound();
            }

            return Ok();
        }

        //Metodo para deletar evento por ID
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvento(int id)
        {
            var deleted = await _eventoService.DeleteEventoAsync(id);
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }

        //Metodo para buscar evento por ID da empresa
        [HttpGet("empresa/{id}")]
        public async Task<IActionResult> GetEventosByEmpresaId(int id)
        {
            var eventos = await _eventoService.GetEventosByEmpresaIdAsync(id);
            return Ok(eventos);
        }

        //Metodo para buscar eventos simples por ID da empresa com retorno simples
        [HttpGet("empresa/simples/{id}")]
        public async Task<IActionResult> GetAllEventoByEmpresaIdAsync(int id)
        {
            var eventos = await _eventoService.GetAllEventoByEmpresaIdAsync(id);
            return Ok(eventos);
        }

    }

}