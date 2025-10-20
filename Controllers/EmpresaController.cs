using Microsoft.AspNetCore.Mvc;
using Frellas1.Services;
using Frellas1.DTOs;

namespace Frellas1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpresaController : ControllerBase
    {
        private readonly IEmpresaService _empresaService;

        public EmpresaController(IEmpresaService empresaService)
        {
            _empresaService = empresaService;
        }

        //Metodo para criar empresa
        [HttpPost]
        public async Task<IActionResult> CreateEmpresa([FromBody] CreateEmpresaRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request is null.");
            }

            // Usar service para validações(fazer)
            if (!await _empresaService.ValidateEmpresaDataAsync(request))
            {
                return BadRequest("Invalid empresa data. CNPJ must be 14 characters, and razao_social and nome_fantasia must be at least 3 characters.");
            }

            try
            {
                var createdEmpresa = await _empresaService.CreateEmpresaAsync(request);
                return CreatedAtAction(nameof(GetEmpresaById), new { id = createdEmpresa.id_empresa }, createdEmpresa);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        //Metodo para buscar empresa por ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmpresaById(int id)
        {
            var empresa = await _empresaService.GetEmpresaByIdAsync(id);
            if (empresa == null)
            {
                return NotFound();
            }
            return Ok(empresa);
        }
        //Metodo para buscar todas as empresas
        [HttpGet]
        public async Task<IActionResult> GetAllEmpresas()
        {
            var empresas = await _empresaService.GetAllEmpresasAsync();
            return Ok(empresas);
        }

        //Metodo para atualizar empresa por ID
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateEmpresa(int id, [FromBody] UpdateEmpresaRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request is null.");
            }

            var updatedEmpresa = await _empresaService.UpdateEmpresaAsync(id, request);
            if (updatedEmpresa == null)
            {
                return NotFound();
            }
            return Ok(updatedEmpresa);
        }

        //Metodo para deletar empresa por ID
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmpresa(int id)
        {
            var success = await _empresaService.DeleteEmpresaAsync(id);
            if (!success)
            {
                return NotFound();
            }
            return NoContent();
        }


    }

}