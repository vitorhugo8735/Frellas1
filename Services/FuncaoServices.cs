using Frellas1.DTOs;
using Frellas1.Models;
using Frellas1.Data;
using Microsoft.EntityFrameworkCore;

namespace Frellas1.Services
{
    public interface IFuncaoServices
    {
        Task<ReponseFuncaoRequest> CreateAsync(CreateFuncaoRequest request);
        Task<ReponseFuncaoRequest> GetByIdAsync(int id);
        Task<List<ReponseFuncaoRequest>> GetAllAsync();
        Task<List<ReponseFuncaoRequest>> GetAllByNameAsync(string name);
        Task<bool> UpdateAsync(int id, UpdateFuncaoRequest request);
        Task<bool> DeleteAsync(int id);
    }

    public class FuncaoServices : IFuncaoServices
    {
        private readonly AppDBContext _context;

        public FuncaoServices(AppDBContext context)
        {
            _context = context;
        }

        //Metodo para criar Funcao
        public async Task<ReponseFuncaoRequest> CreateAsync(CreateFuncaoRequest request)
        {
            var funcao = new Models.Funcao
            {
                nome = request.nome,
                descricao = request.descricao,
                ativa = request.ativa
            };

            _context.Funcao.Add(funcao);
            await _context.SaveChangesAsync();

            return new ReponseFuncaoRequest
            {
                id_funcao = funcao.id_funcao,
                nome = funcao.nome,
                descricao = funcao.descricao,
                ativa = funcao.ativa
            };
        }

        //Metodo para buscar Funcao por ID
        public async Task<ReponseFuncaoRequest> GetByIdAsync(int id)
        {
            var funcao = await _context.Funcao.FindAsync(id);
            if (funcao == null) return null;

            return new ReponseFuncaoRequest
            {
                id_funcao = funcao.id_funcao,
                nome = funcao.nome,
                descricao = funcao.descricao,
                ativa = funcao.ativa
            };
        }

        //Metodo para buscar todas as Funcoes
        public async Task<List<ReponseFuncaoRequest>> GetAllAsync()
        {
            var Funcao = await _context.Funcao.ToListAsync();
            return Funcao.Select(funcao => new ReponseFuncaoRequest
            {
                id_funcao = funcao.id_funcao,
                nome = funcao.nome,
                descricao = funcao.descricao,
                ativa = funcao.ativa
            }).ToList();
        }


        //Metodo para atualizar Funcao por ID
        public async Task<bool> UpdateAsync(int id, UpdateFuncaoRequest request)
        {
            var funcao = await _context.Funcao.FindAsync(id);
            if (funcao == null)
            {
                return false;
            }

            // Atualiza apenas os campos que não são nulos no request por meio de verificações lambda's
            if (request.nome != null) funcao.nome = request.nome;
            if (request.descricao != null) funcao.descricao = request.descricao;
            if (request.ativa != null) funcao.ativa = request.ativa;

            await _context.SaveChangesAsync();

            return true;
        }

        //Metodo para deletar Funcao por ID
        public async Task<bool> DeleteAsync(int id)
        {
            var funcao = await _context.Funcao.FindAsync(id);
            if (funcao == null)
            {
                return false;
            }

            _context.Funcao.Remove(funcao);
            await _context.SaveChangesAsync();

            return true;
        }

        //Metodo para buscar todas as Funcoes por Nome
        public async Task<List<ReponseFuncaoRequest>> GetAllByNameAsync(string name)
        {
            var funcoes = await _context.Funcao
                .Where(f => f.nome.Contains(name))
                .ToListAsync();

            return funcoes.Select(funcao => new ReponseFuncaoRequest
            {
                id_funcao = funcao.id_funcao,
                nome = funcao.nome,
                descricao = funcao.descricao,
                ativa = funcao.ativa
            }).ToList();
        }
    }
}