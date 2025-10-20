using Microsoft.AspNetCore.Mvc;
using Frellas1.DTOs;
using Frellas1.Services;

namespace Frellas1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Freelancer_DisponibilidadeController : ControllerBase
    {
        private readonly IFreelancer_DisponibilidadeServices _Freelancer_DisponibilidadeServices;

        public Freelancer_DisponibilidadeController(IFreelancer_DisponibilidadeServices Freelancer_DisponibilidadeServices)
        {
            _Freelancer_DisponibilidadeServices = Freelancer_DisponibilidadeServices;
        }

        [HttpPost]
        public async Task<ActionResult<CreateFreelancer_DisponibilidadeRequest>> CreateFreelancer_Disponibilidade([FromBody] CreateFreelancer_DisponibilidadeRequest request)
        {
            if (request == null)
            {
                return BadRequest("Freelancer_Disponibilidade is null.");
            }
            try
            {
                var createdFreelancer_Disponibilidade = await _Freelancer_DisponibilidadeServices.CreateFreelancer_DisponibilidadeAsync(request);
                return CreatedAtAction(nameof(GetFreelancer_DisponibilidadeById), new { id = createdFreelancer_Disponibilidade.id_disp }, createdFreelancer_Disponibilidade);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //Metodo para buscar Freelancer_Disponibilidade por ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Freelancer_DisponibilidadeResponse>> GetFreelancer_DisponibilidadeById(int id)
        {
            var freelancer_Disponibilidade = await _Freelancer_DisponibilidadeServices.GetFreelancer_DisponibilidadeById(id);
            if (freelancer_Disponibilidade == null)
            {
                return NotFound();
            }
            return Ok(freelancer_Disponibilidade);
        }

        //Metodo para buscar todas as Freelancer_Disponibilidade
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Freelancer_DisponibilidadeResponse>>> GetAllFreelancer_DisponibilidadesAsync()
        {
            var freelancer_Disponibilidades = await _Freelancer_DisponibilidadeServices.GetAllFreelancer_DisponibilidadesAsync();
            return Ok(freelancer_Disponibilidades);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateFreelancer_Disponibilidade(int id, [FromBody] UpdateFreelancer_DisponibilidadeRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request is null.");
            }

            var result = await _Freelancer_DisponibilidadeServices.UpdateFreelancer_DisponibilidadeAsync(id, request);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFreelancer_Disponibilidade(int id)
        {
            var result = await _Freelancer_DisponibilidadeServices.DeleteFreelancer_DisponibilidadeAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}