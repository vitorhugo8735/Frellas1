using Microsoft.AspNetCore.Mvc;
using Frellas1.Services;
using Frellas1.DTOs;

namespace Frellas1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FuncaoController : ControllerBase
    {
        private readonly IFuncaoServices _funcaoServices;

        public FuncaoController(IFuncaoServices funcaoServices)
        {
            _funcaoServices = funcaoServices;
        }

        //Metodo para criar Funcao
        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] CreateFuncaoRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request is null.");
            }

            try
            {
                var createdFuncao = await _funcaoServices.CreateAsync(request);
                // Use Created with Url.Action to avoid route resolution issues
                var location = Url.Action(
                    nameof(GetByIdAsync),
                    new { id = createdFuncao.id_funcao }
                );
                return Created(location, createdFuncao);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //Metodo para buscar Funcao por ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var result = await _funcaoServices.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        //Metodo para buscar todas as Funcoes
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var result = await _funcaoServices.GetAllAsync();
            return Ok(result);
        }


        //Metodo para atualizar Funcao por ID
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] UpdateFuncaoRequest request)
        {
            var result = await _funcaoServices.UpdateAsync(id, request);
            if (!result) return NotFound();
            return NoContent();
        }

        //Metodo para deletar Funcao por ID
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var result = await _funcaoServices.DeleteAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        //Metodo para buscar todas as Funcoes por Nome
        [HttpGet("search")]
        public async Task<IActionResult> GetAllByNameAsync([FromQuery] string name)
        {
            var result = await _funcaoServices.GetAllByNameAsync(name);
            return Ok(result);
        }
    }
}