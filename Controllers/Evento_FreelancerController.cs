using Microsoft.AspNetCore.Mvc;
using Frellas1.Services;
using Frellas1.DTOs;
using Frellas1.Models;

namespace Frellas1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Evento_FreelancerController : ControllerBase
    {
        private readonly IEvento_FreelancerService _Evento_FreelancerService;

        public Evento_FreelancerController(IEvento_FreelancerService Evento_FreelancerService)
        {
            _Evento_FreelancerService = Evento_FreelancerService;
        }

        // Metodo para criar evento_freelancer
        [HttpPost]
        public async Task<IActionResult> CreateEvento_Freelancer([FromBody] CreateEvento_FreelancerRequest request)
        {
            if (request == null)
            {
                return BadRequest("Evento_Freelancer is null.");
            }

            try
            {
                var createdEvento_Freelancer = await _Evento_FreelancerService.CreateEvento_FreelancerAsync(request);
                return CreatedAtAction(nameof(GetEvento_FreelancerById), new { id = createdEvento_Freelancer.id_evento_freelancer }, createdEvento_Freelancer);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //Metodo para buscar evento_freelancer por ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEvento_FreelancerById(int id)
        {
            var evento_Freelancer = await _Evento_FreelancerService.GetEvento_FreelancerById(id);
            if (evento_Freelancer == null)
            {
                return NotFound();
            }
            return Ok(evento_Freelancer);
        }

        //Metodo para buscar todos os evento_freelancer
        [HttpGet]
        public async Task<IActionResult> GetAllEvento_FreelancersAsync()
        {
            var evento_Freelancers = await _Evento_FreelancerService.GetAllEvento_FreelancersAsync();
            return Ok(evento_Freelancers);
        }

        //Metodo para buscar evento_freelancer por UserID
        [HttpGet("user/{id}")]
        public async Task<IActionResult> GetEvento_FreelancerByUserId(int id)
        {
            var evento_Freelancer = await _Evento_FreelancerService.GetEvento_FreelancerByUserId(id);
            if (evento_Freelancer == null)
            {
                return NotFound();
            }
            return Ok(evento_Freelancer);
        }

        //Metodo para buscar evento_freelancer por EventoID
        [HttpGet("evento/{id}")]
        public async Task<IActionResult> GetEvento_FreelancerByEventoId(int id)
        {
            var evento_Freelancer = await _Evento_FreelancerService.GetEvento_FreelancerByEventoId(id);
            if (evento_Freelancer == null)
            {
                return NotFound();
            }
            return Ok(evento_Freelancer);
        }

        //Metodo para verificar se ja existe candidatura
        [HttpGet("verifica-candidatura")]
        public async Task<IActionResult?> VerificaCandidatura(int id_evento, int id_freelancer)
        {
            var response = await _Evento_FreelancerService.VerificaCandidaturaAsync(id_evento, id_freelancer);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        //Metodo para atualizar evento_freelancer por ID
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateEvento_Freelancer(int id, [FromBody] UpdateEvento_FreelancerRequest request)
        {
            if (request == null)
            {
                return BadRequest("Evento_Freelancer is null.");
            }

            try
            {
                var updatedEntity = await _Evento_FreelancerService.UpdateEvento_FreelancerAsync(id, request);
                // serviço lança KeyNotFoundException se não existir e InvalidOperationException para payload inválido
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                // log se tiver logger; retornar 500 com mensagem genérica
                return StatusCode(500, "Erro interno: " + ex.Message);
            }
        }

        //Metodo para deletar evento_freelancer por ID
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvento_FreelancerByIdAsync(int id)
        {
            var deleted = await _Evento_FreelancerService.DeleteEvento_FreelancerByIdAsync(id);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }

}