using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Frellas1.DTOs;
using Frellas1.Models;
using Frellas1.Data;

namespace Frellas1.Services
{
    public interface IEvento_FreelancerService
    {
        Task<Evento_Freelancer> CreateEvento_FreelancerAsync(CreateEvento_FreelancerRequest request);
        Task<Evento_Freelancer?> GetEvento_FreelancerById(int id);
        Task<Evento_Freelancer?> GetEvento_FreelancerByUserId(int id);
        Task<IEnumerable<Evento_Freelancer>> GetEvento_FreelancerByEventoId(int id);
        Task<Evento_FreelancerVerificaCandidaturaoResponse?> VerificaCandidaturaAsync(int id_evento, int id_freelancer);
        Task<IEnumerable<Evento_Freelancer>> GetAllEvento_FreelancersAsync();
        Task<Evento_Freelancer> UpdateEvento_FreelancerAsync(int id, UpdateEvento_FreelancerRequest request);
        Task<bool> DeleteEvento_FreelancerByIdAsync(int id);
    }

    public class Evento_FreelancerService : IEvento_FreelancerService
    {
        private readonly AppDBContext _context;

        public Evento_FreelancerService(AppDBContext context)
        {
            _context = context;
        }


        //Metodo para criar evento_freelancer
        public async Task<Evento_Freelancer> CreateEvento_FreelancerAsync(CreateEvento_FreelancerRequest request)
        {
            var evento_Freelancer = new Evento_Freelancer
            {
                id_evento = request.id_evento,
                id_funcao = request.id_funcao,
                id_evento_funcao = request.id_evento_funcao,
                id_freelancer = request.id_freelancer,
                status = request.status,
                valor_pago = request.valor_pago,
                checkin = request.checkin,
                checkout = request.checkout
            };
            _context.Evento_Freelancer.Add(evento_Freelancer);
            await _context.SaveChangesAsync();
            return evento_Freelancer;
        }

        //Metodo para buscar evento_freelancer por ID
        public async Task<Evento_Freelancer?> GetEvento_FreelancerById(int id)
        {
            var evento_Freelancer = await _context.Evento_Freelancer.FindAsync(id);
            if (evento_Freelancer == null)
            {
                return null;
            }
            return evento_Freelancer;
        }

        //Metodo para buscar todos os evento_freelancer
        public async Task<IEnumerable<Evento_Freelancer>> GetAllEvento_FreelancersAsync()
        {
            return await _context.Evento_Freelancer.ToListAsync();
        }

        //Metodo para buscar evento_freelancer por ID do usuario
        public async Task<Evento_Freelancer?> GetEvento_FreelancerByUserId(int id)
        {
            var evento_Freelancer = await _context.Evento_Freelancer.FirstOrDefaultAsync(ef => ef.id_freelancer == id);
            if (evento_Freelancer == null)
            {
                return null;
            }
            return evento_Freelancer;
        }

        //Metodo para buscar evento_freelancer(s) por ID do evento — retorna todos os correspondentes
        public async Task<IEnumerable<Evento_Freelancer>> GetEvento_FreelancerByEventoId(int id)
        {
            var resultados = await _context.Evento_Freelancer
                .Where(ef => ef.id_evento == id)
                .ToListAsync();

            return resultados;
        }


        //Metodo para verificar se ja existe candidatura
        public async Task<Evento_FreelancerVerificaCandidaturaoResponse?> VerificaCandidaturaAsync(int id_evento, int id_freelancer)
        {
            var candidatura = await _context.Evento_Freelancer.FirstOrDefaultAsync(ef =>
                ef.id_evento == id_evento &&
                ef.id_freelancer == id_freelancer);

            var response = new Evento_FreelancerVerificaCandidaturaoResponse
            {
                id_evento = id_evento,
                id_freelancer = id_freelancer,
                possui_candidatura = candidatura != null
            };

            return response;
        }

        // Metodo para atualizar evento_freelancer por ID
        public async Task<Evento_Freelancer> UpdateEvento_FreelancerAsync(int id, UpdateEvento_FreelancerRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            // carregar entidade existente (rastreadA pelo contexto)
            var entity = await _context.Evento_Freelancer.FindAsync(id);
            if (entity == null)
            {
                throw new KeyNotFoundException($"Registro Evento_Freelancer com id {id} não encontrado.");
            }

            // Aplicar somente campos não-nulos explicitamente.
            // Ajuste nomes conforme seu DTO real (ex.: checkin, checkout, status, valor_pago, id_evento).
            if (request.checkin != null) entity.checkin = request.checkin;
            if (request.checkout != null) entity.checkout = request.checkout;
            if (!string.IsNullOrWhiteSpace(request.status)) entity.status = request.status;
            if (request.valor_pago != null)
            {
                entity.valor_pago = request.valor_pago;
            }

            // Proteção/validação para FK: só alterar se informado explicitamente no request
            // Observação: alguns DTOs de update usam int não-nullable, então o campo pode chegar com 0 (não informado).
            // Tratar apenas valores válidos (>0) como "fornecidos" pelo cliente.
            if (request.id_evento > 0)
            {
                // use o nome do DbSet conforme definido em AppDBContext (ex.: Eventos)
                var evExists = await _context.Eventos.AnyAsync(e => e.id_evento == request.id_evento);
                if (!evExists)
                {
                    throw new InvalidOperationException($"Evento informado (id_evento={request.id_evento}) não existe.");
                }

                // Atribuir FK explicitamente após validação
                entity.id_evento = request.id_evento;
            }

            // NÃO chamar _context.Evento_Freelancer.Update(entity) nem _context.Entry(entity).State = ...
            // A entidade foi carregada do contexto e já está sendo rastreada; somente salvar.
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                throw;
            }

            return entity;
        }

        //Metodo para deletar evento_freelancer por ID
        public async Task<bool> DeleteEvento_FreelancerByIdAsync(int id)
        {
            var evento_Freelancer = await _context.Evento_Freelancer.FindAsync(id);
            if (evento_Freelancer == null)
            {
                return false;
            }
            _context.Evento_Freelancer.Remove(evento_Freelancer);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}