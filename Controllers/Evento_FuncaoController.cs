using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Frellas1.Models;
using Frellas1.Services;
using Frellas1.DTOs;

namespace Frellas1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Evento_FuncaoController : ControllerBase
    {
        private readonly IEvento_FuncaoService _Evento_Funcao;

        public Evento_FuncaoController(IEvento_FuncaoService Evento_Funcao)
        {
            _Evento_Funcao = Evento_Funcao;
        }

        // Metodo para criar evento_funcao
        [HttpPost]
        public async Task<IActionResult> CreateEvento_Funcao([FromBody] CreateEvento_FuncaoRequest request)
        {
            if (request == null)
            {
                return BadRequest("Evento_Funcao is null.");
            }

            try
            {
                var createdEvento_Funcao = await _Evento_Funcao.CreateEvento_FuncaoAsync(request);
                return CreatedAtAction(nameof(GetEvento_FuncaoById), new { id = createdEvento_Funcao.id_evento_funcao }, createdEvento_Funcao);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //Metodo para buscar evento_funcao por ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEvento_FuncaoById(int id)
        {
            var evento_Funcao = await _Evento_Funcao.GetEvento_FuncaoByIdAsync(id);
            if (evento_Funcao == null)
            {
                return NotFound();
            }
            return Ok(evento_Funcao);
        }

        //Metodo para buscar todos os evento_funcao
        [HttpGet]
        public async Task<IActionResult> GetAllEvento_FuncaosAsync()
        {
            var evento_Funcaos = await _Evento_Funcao.GetAllEvento_FuncaosAsync();
            return Ok(evento_Funcaos);
        }

        //Metodo para atualizar evento_funcao por ID
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateEvento_FuncaoAsync(int id, [FromBody] UpdateEvento_FuncaoRequest request)
        {
            if (request == null)
            {
                return BadRequest("Evento_Funcao is null.");
            }

            var updated = await _Evento_Funcao.UpdateEvento_FuncaoAsync(id, request);
            if (!updated)
            {
                return NotFound();
            }
            return NoContent();
        }

        // Metodo para deletar evento_funcao por ID
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvento_FuncaoByIdAsync(int id)
        {
            var deleted = await _Evento_Funcao.DeleteEvento_FuncaoByIdAsync(id);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpGet("evento/{id_evento}")]
        public async Task<IActionResult> GetEvento_FuncaosByEventoIdAsync(int id_evento)
        {
            var evento_Funcaos = await _Evento_Funcao.GetEvento_FuncaosByEventoIdAsync(id_evento);
            return Ok(evento_Funcaos);
        }
    }
}