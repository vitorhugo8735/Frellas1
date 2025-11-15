using Frellas1.DTOs;
using Frellas1.Data;
using Frellas1.Models;
using Microsoft.EntityFrameworkCore;

namespace Frellas1.Services
{
    public interface IFreelancer_FuncaoService
    {
        Task<CreateFreelancer_FuncaoRequest> CreateFreelancer_FuncaoAsync(CreateFreelancer_FuncaoRequest freelancer_Funcao);
        Task<ResponseFreelancer_FuncaoRequest?> GetFreelancer_FuncaoByIdAsync(int id);
        Task<IEnumerable<ResponseFreelancer_FuncaoRequest>> GetAllFreelancer_FuncaosAsync();
        Task<IEnumerable<ResponseFreelancer_FuncaoRequest>> GetFreelancer_FuncaosByFreelancerIdAsync(int freelancerId);
        Task<bool> UpdateFreelancer_FuncaoAsync(int id, UpdateFreelancer_FuncaoRequest freelancer_Funcao);
        Task<bool> DeleteFreelancer_FuncaoAsync(int id);
    }

    public class Freelancer_FuncaoService : IFreelancer_FuncaoService
    {

        private readonly AppDBContext _context;

        public Freelancer_FuncaoService(AppDBContext context)
        {
            _context = context;
        }

        //Metodo para criar funcao
        public async Task<CreateFreelancer_FuncaoRequest> CreateFreelancer_FuncaoAsync(CreateFreelancer_FuncaoRequest freelancer_Funcao)
        {
            var newFreelancer_Funcao = new Freelancer_Funcao
            {
                id_freelancer = freelancer_Funcao.id_freelancer,
                id_funcao = freelancer_Funcao.id_funcao,
                nivel_proficiencia = freelancer_Funcao.nivel_proficiencia,
                certificado = freelancer_Funcao.certificado,
                valor_base = freelancer_Funcao.valor_base,
                observacoes = freelancer_Funcao.observacoes
            };
            await _context.Freelancer_Funcao.AddAsync(newFreelancer_Funcao);
            await _context.SaveChangesAsync();

            return freelancer_Funcao;
        }

        //Metodo para buscar funcao por ID
        public async Task<ResponseFreelancer_FuncaoRequest?> GetFreelancer_FuncaoByIdAsync(int id)
        {
            var Funcao = await _context.Freelancer_Funcao.FindAsync(id);
            if (Funcao == null)
            {
                return null;
            }
            return new ResponseFreelancer_FuncaoRequest
            {
                id_freelancer_funcao = Funcao.id_freelancer_funcao,
                id_freelancer = Funcao.id_freelancer,
                id_funcao = Funcao.id_funcao,
                nivel_proficiencia = Funcao.nivel_proficiencia,
                certificado = Funcao.certificado,
                valor_base = Funcao.valor_base,
                observacoes = Funcao.observacoes
            };
        }

        //Metodo para buscar todos Freelancer_Funcao
        public async Task<IEnumerable<ResponseFreelancer_FuncaoRequest>> GetAllFreelancer_FuncaosAsync()
        {
            var ExistingId = await _context.Freelancer_Funcao.ToListAsync();
            if (ExistingId == null || ExistingId.Count == 0)
            {
                return Enumerable.Empty<ResponseFreelancer_FuncaoRequest>();
            }
            return ExistingId.Select(Funcao => new ResponseFreelancer_FuncaoRequest
            {
                id_freelancer_funcao = Funcao.id_freelancer_funcao,
                id_freelancer = Funcao.id_freelancer,
                id_funcao = Funcao.id_funcao,
                nivel_proficiencia = Funcao.nivel_proficiencia,
                certificado = Funcao.certificado,
                valor_base = Funcao.valor_base,
                observacoes = Funcao.observacoes
            });
        }

        //Metodo para buscar todas as funcoes de um freelancer por ID
        public async Task<IEnumerable<ResponseFreelancer_FuncaoRequest>> GetFreelancer_FuncaosByFreelancerIdAsync(int freelancerId)
        {
            var funcoes = await _context.Freelancer_Funcao
                .Where(ff => ff.id_freelancer == freelancerId)
                .ToListAsync();

            return funcoes.Select(funcao => new ResponseFreelancer_FuncaoRequest
            {
                id_freelancer_funcao = funcao.id_freelancer_funcao,
                id_freelancer = funcao.id_freelancer,
                id_funcao = funcao.id_funcao,
                nivel_proficiencia = funcao.nivel_proficiencia,
                certificado = funcao.certificado,
                valor_base = funcao.valor_base,
                observacoes = funcao.observacoes
            });
        }

        //Metodo para atualizar Freelancer_Funcao por ID
        public async Task<bool> UpdateFreelancer_FuncaoAsync(int id, UpdateFreelancer_FuncaoRequest request)
        {
            var existingFuncao = await _context.Freelancer_Funcao.FindAsync(id);
            if (existingFuncao == null)
            {
                return false;
            }

            // Atualiza os campos somente que os valores não forem nulos por meio de verificações lambda's
            if (request.id_freelancer != null) existingFuncao.id_freelancer = request.id_freelancer;
            if (request.id_funcao != null) existingFuncao.id_funcao = request.id_funcao;
            if (request.nivel_proficiencia != null) existingFuncao.nivel_proficiencia = request.nivel_proficiencia;
            if (request.certificado != null) existingFuncao.certificado = request.certificado;
            if (request.valor_base != null) existingFuncao.valor_base = request.valor_base;
            if (request.observacoes != null) existingFuncao.observacoes = request.observacoes;

            _context.Freelancer_Funcao.Update(existingFuncao);
            await _context.SaveChangesAsync();

            return true;
        }

        //Metodo para deletar Freelancer_Funcao por ID
        public async Task<bool> DeleteFreelancer_FuncaoAsync(int id)
        {
            var existingFuncao = await _context.Freelancer_Funcao.FindAsync(id);
            if (existingFuncao == null)
            {
                return false;
            }

            _context.Freelancer_Funcao.Remove(existingFuncao);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}