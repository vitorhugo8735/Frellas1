using Frellas1.Data;
using Microsoft.EntityFrameworkCore;
using Frellas1.Models;
using AutoMapper;
using Frellas1.DTOs;

namespace Frellas1.Services
{
    public interface IEmpresaService
    {
        Task<EmpresaResponse> CreateEmpresaAsync(CreateEmpresaRequest request);
        Task<EmpresaResponse?> GetEmpresaByIdAsync(int id);
        Task<EmpresaResponse?> UpdateEmpresaAsync(int id, UpdateEmpresaRequest request);
        Task<bool> DeleteEmpresaAsync(int id);
        Task<IEnumerable<EmpresaResponse>> GetAllEmpresasAsync();
        Task<EmpresaResponse?> GetEmpresaByCnpjAsync(string cnpj);
        Task<bool> ValidateEmpresaDataAsync(CreateEmpresaRequest request);
    }

    public class EmpresaService : IEmpresaService
    {
        private readonly AppDBContext _context;
        private readonly IMapper _mapper;

        public EmpresaService(AppDBContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        //Metodo para criar empresa
        public async Task<EmpresaResponse> CreateEmpresaAsync(CreateEmpresaRequest request)
        {
            /*
            // Validações de negócio
            if (await CnpjAlreadyExistsAsync(request.cnpj))
            {
                throw new InvalidOperationException("CNPJ já está em uso");
            }
            */

            // Usando AutoMapper para criar entidade Empresa
            var empresa = _mapper.Map<Empresa>(request);

            _context.Empresas.Add(empresa);
            await _context.SaveChangesAsync();
            await _context.Entry(empresa).ReloadAsync(); // Garante que data_cadastro venha do banco

            return _mapper.Map<EmpresaResponse>(empresa);
        }

        // Busca empresa por ID
        public async Task<EmpresaResponse?> GetEmpresaByIdAsync(int id)
        {
            var empresa = await _context.Empresas.FindAsync(id);
            return empresa == null ? null : _mapper.Map<EmpresaResponse>(empresa);
        }

        // Atualiza empresa
        public async Task<EmpresaResponse?> UpdateEmpresaAsync(int id, UpdateEmpresaRequest request)
        {
            var empresa = await _context.Empresas.FindAsync(id);
            if (empresa == null) return null;
            _mapper.Map(request, empresa);
            await _context.SaveChangesAsync();
            return _mapper.Map<EmpresaResponse>(empresa);
        }

        // Remove empresa
        public async Task<bool> DeleteEmpresaAsync(int id)
        {
            var empresa = await _context.Empresas.FindAsync(id);
            if (empresa == null) return false;
            _context.Empresas.Remove(empresa);
            await _context.SaveChangesAsync();
            return true;
        }

        // Lista todas empresas
        public async Task<IEnumerable<EmpresaResponse>> GetAllEmpresasAsync()
        {
            var empresas = await _context.Empresas.ToListAsync();
            return empresas.Select(e => _mapper.Map<EmpresaResponse>(e));
        }

        // Busca empresa por CNPJ
        public async Task<EmpresaResponse?> GetEmpresaByCnpjAsync(string cnpj)
        {
            var empresa = await _context.Empresas.FirstOrDefaultAsync(e => e.cnpj == cnpj);
            return empresa == null ? null : _mapper.Map<EmpresaResponse>(empresa);
        }

        // Valida dados da empresa (exemplo: CNPJ único)
        public async Task<bool> ValidateEmpresaDataAsync(CreateEmpresaRequest request)
        {
            return !await _context.Empresas.AnyAsync(e => e.cnpj == request.cnpj);
        }
    }
}