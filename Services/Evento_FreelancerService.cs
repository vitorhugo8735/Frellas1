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
        Task<IEnumerable<Evento_Freelancer>> GetAllEvento_FreelancersAsync();
        Task<bool> UpdateEvento_FreelancerAsync(int id, UpdateEvento_FreelancerRequest request);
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

        //Metodo para atualizar evento_freelancer por ID
        public async Task<bool> UpdateEvento_FreelancerAsync(int id, UpdateEvento_FreelancerRequest request)
        {
            var evento_Fre = await _context.Evento_Freelancer.FindAsync(id);
            if (evento_Fre == null)
            {
                return false;
            }

            // Atualiza apenas os campos que não são nulos no request por meio de verificações lambda's
            if (request.id_evento != null) evento_Fre.id_evento = request.id_evento;
            if (request.id_funcao != null) evento_Fre.id_funcao = request.id_funcao;
            if (request.id_evento_funcao != null) evento_Fre.id_evento_funcao = request.id_evento_funcao;
            if (request.id_freelancer != null) evento_Fre.id_freelancer = request.id_freelancer;
            if (request.status != null) evento_Fre.status = request.status;
            if (request.valor_pago != null) evento_Fre.valor_pago = request.valor_pago;
            if (request.checkin != null) evento_Fre.checkin = request.checkin;
            if (request.checkout != null) evento_Fre.checkout = request.checkout;

            _context.Evento_Freelancer.Update(evento_Fre);
            await _context.SaveChangesAsync();
            return true;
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