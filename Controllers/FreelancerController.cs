using Microsoft.AspNetCore.Mvc;
using Frellas1.Services;
using Frellas1.DTOs;

namespace Frellas1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FreelancerController : ControllerBase
    {
        private readonly IFreelancerService _freelancerService;

        public FreelancerController(IFreelancerService freelancerService)
        {
            _freelancerService = freelancerService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateFreelancer([FromBody] CreateFreelancerRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request is null.");
            }

            if (!await _freelancerService.ValidateFreelancerDataAsync(request))
            {
                return BadRequest("Dados inválidos.");
            }

            try
            {
                var result = await _freelancerService.CreateFreelancerAsync(request);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetFreelancer(int id)
        {
            var freelancer = await _freelancerService.GetFreelancerByIdAsync(id);
            if (freelancer == null)
            {
                return NotFound();
            }

            return Ok(freelancer);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllFreelancers()
        {
            var freelancers = await _freelancerService.GetAllFreelancersAsync();
            return Ok(freelancers);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateFreelancer(int id, [FromBody] UpdateFreelancerRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request is null.");
            }

            try
            {
                var result = await _freelancerService.UpdateFreelancerAsync(id, request);
                if (result == null)
                {
                    return NotFound();
                }

                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFreelancer(int id)
        {
            var success = await _freelancerService.DeleteFreelancerAsync(id);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpGet("email/{email}")]
        public async Task<IActionResult> GetFreelancerByEmail(string email)
        {
            var freelancer = await _freelancerService.GetFreelancerByEmailAsync(email);
            if (freelancer == null)
            {
                return NotFound();
            }

            return Ok(freelancer);
        }
    }
}