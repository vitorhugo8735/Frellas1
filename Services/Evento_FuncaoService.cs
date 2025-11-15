using Frellas1.Data;
using Frellas1.Models;
using Frellas1.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Frellas1.Services
{
    public interface IEvento_FuncaoService
    {
        Task<Evento_Funcao> CreateEvento_FuncaoAsync(CreateEvento_FuncaoRequest request);
        Task<Evento_Funcao?> GetEvento_FuncaoByIdAsync(int id);
        Task<IEnumerable<Evento_Funcao>> GetAllEvento_FuncaosAsync();
        Task<IEnumerable<Evento_Funcao>> GetEvento_FuncaosByEventoIdAsync(int id_evento);
        Task<bool> UpdateEvento_FuncaoAsync(int id, UpdateEvento_FuncaoRequest request);
        Task<bool> DeleteEvento_FuncaoByIdAsync(int id);
    }

    public class Evento_FuncaoService : IEvento_FuncaoService
    {
        private readonly AppDBContext _context;

        public Evento_FuncaoService(AppDBContext context)
        {
            _context = context;
        }

        //Metodo para criar evento_funcao
        public async Task<Evento_Funcao> CreateEvento_FuncaoAsync(CreateEvento_FuncaoRequest request)
        {
            var evento_Funcao = new Evento_Funcao
            {
                id_evento = request.id_evento,
                id_funcao = request.id_funcao,
                quantidade = request.quantidade
            };

            _context.Evento_Funcao.Add(evento_Funcao);
            await _context.SaveChangesAsync();
            return evento_Funcao;
        }

        //Metodo para buscar evento_funcao por ID
        public async Task<Evento_Funcao?> GetEvento_FuncaoByIdAsync(int id)
        {
            var evento_F = await _context.Evento_Funcao.FindAsync(id);
            if (evento_F == null)
            {
                return null;
            }
            return evento_F;
        }

        //Metodo para buscar todos os evento_funcao
        public async Task<IEnumerable<Evento_Funcao>> GetAllEvento_FuncaosAsync()
        {
            return await _context.Evento_Funcao.ToListAsync();
        }

        //Metodo para buscar evento_funcao por ID do evento
        public async Task<IEnumerable<Evento_Funcao>> GetEvento_FuncaosByEventoIdAsync(int id_evento)
        {
            return await _context.Evento_Funcao
                .Where(ef => ef.id_evento == id_evento)
                .ToListAsync();
        }

        //Metodo para atualizar evento_funcao por ID
        public async Task<bool> UpdateEvento_FuncaoAsync(int id, UpdateEvento_FuncaoRequest request)
        {
            var evento_Func = await _context.Evento_Funcao.FindAsync(id);
            if (evento_Func == null)
            {
                return false;
            }

            // Atualiza apenas os campos que não são nulos no request por meio de verificações lambda's
            if (request.id_evento.HasValue) evento_Func.id_evento = request.id_evento.Value;
            if (request.id_funcao.HasValue) evento_Func.id_funcao = request.id_funcao.Value;
            if (request.quantidade.HasValue) evento_Func.quantidade = request.quantidade.Value;

            _context.Evento_Funcao.Update(evento_Func);
            await _context.SaveChangesAsync();
            return true;
        }

        // Metodo para deletar evento_funcao por ID
        public async Task<bool> DeleteEvento_FuncaoByIdAsync(int id)
        {
            var evento_Funcao = await _context.Evento_Funcao.FindAsync(id);
            if (evento_Funcao == null)
            {
                return false;
            }

            _context.Evento_Funcao.Remove(evento_Funcao);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}