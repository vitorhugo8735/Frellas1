using Frellas1.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Frellas1.Models;
using Frellas1.DTOs;
using Frellas1.Services;

namespace Frellas1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Freelancer_FuncaoController : ControllerBase
    {
        private readonly IFreelancer_FuncaoService _freelancer_FuncaoService;

        public Freelancer_FuncaoController(IFreelancer_FuncaoService freelancer_FuncaoService)
        {
            _freelancer_FuncaoService = freelancer_FuncaoService;
        }

        // Metodo para criar Freelancer_Funcao
        [HttpPost]
        public async Task<IActionResult> CreateFreelancer_FuncaoAsync([FromBody] CreateFreelancer_FuncaoRequest request)
        {
            if (request == null)
            {
                return BadRequest("Freelancer_Funcao is null.");
            }

            {
                var created = await _freelancer_FuncaoService.CreateFreelancer_FuncaoAsync(request);
                return CreatedAtAction(nameof(GetFreelancer_FuncaoById), new { id = created.id_freelancer_funcao }, created);
            }
        }

        //Metodo para buscar todas as Freelancer_Funcao
        [HttpGet]
        public async Task<IActionResult> GetAllFreelancer_FuncoesAsync()
        {
            var freelancer_Funcaos = await _freelancer_FuncaoService.GetAllFreelancer_FuncaosAsync();
            return Ok(freelancer_Funcaos);
        }

        //Metodo para buscar Freelancer_Funcao por ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetFreelancer_FuncaoById(int id)
        {
            var freelancer_Funcao = await _freelancer_FuncaoService.GetFreelancer_FuncaoByIdAsync(id);
            if (freelancer_Funcao == null)
            {
                return NotFound();
            }
            return Ok(freelancer_Funcao);
        }

        //Metodo para atualizar Freelancer_Funcao por ID
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateFreelancer_Funcao(int id, [FromBody] UpdateFreelancer_FuncaoRequest freelancer_Funcao)
        {
            if (freelancer_Funcao == null)
            {
                return BadRequest("Request is null.");
            }

            var result = await _freelancer_FuncaoService.UpdateFreelancer_FuncaoAsync(id, freelancer_Funcao);
            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }

        //Metodo para deletar Freelancer_Funcao por ID
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFreelancer_Funcao(int id)
        {
            var deleted = await _freelancer_FuncaoService.DeleteFreelancer_FuncaoAsync(id);
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }

        //Metodo para buscar Freelancer_Funcao por ID do Freelancer
        [HttpGet("freelancer/{freelancerId}")]
        public async Task<IActionResult> GetFreelancer_FuncaosByFreelancerId(int freelancerId)
        {
            var funcoes = await _freelancer_FuncaoService.GetFreelancer_FuncaosByFreelancerIdAsync(freelancerId);
            return Ok(funcoes);
        }
    }
}