using Microsoft.EntityFrameworkCore;
using Frellas1.Data;
using Frellas1.Models;
using Frellas1.DTOs;

namespace Frellas1.Services
{
    public interface IFreelancer_DisponibilidadeServices
    {
        Task<CreateFreelancer_DisponibilidadeRequest> CreateFreelancer_DisponibilidadeAsync(CreateFreelancer_DisponibilidadeRequest request);
        Task<Freelancer_DisponibilidadeResponse?> GetFreelancer_DisponibilidadeById(int id);
        Task<IEnumerable<Freelancer_DisponibilidadeResponse>> GetAllFreelancer_DisponibilidadesAsync();
        Task<bool> UpdateFreelancer_DisponibilidadeAsync(int id, UpdateFreelancer_DisponibilidadeRequest request);
        Task<bool> DeleteFreelancer_DisponibilidadeAsync(int id);
    }

    public class Freelancer_DisponibilidadeServices : IFreelancer_DisponibilidadeServices
    {

        private readonly AppDBContext _context;

        public Freelancer_DisponibilidadeServices(AppDBContext context)
        {
            _context = context;
        }

        //Metodo para criar Freelancer_Disponibilidade
        public async Task<CreateFreelancer_DisponibilidadeRequest> CreateFreelancer_DisponibilidadeAsync(CreateFreelancer_DisponibilidadeRequest request)
        {
            var entity = new Freelancer_Disponibilidade
            {
                id_freelancer = request.id_freelancer,
                dia_semana = request.dia_semana,
                manha = request.manha,
                tarde = request.tarde,
                noite = request.noite
            };
            _context.Freelancer_Disponibilidade.Add(entity);
            await _context.SaveChangesAsync();

            return request;
        }

        //Metodo para buscar Freelancer_Disponibilidade por ID
        public async Task<Freelancer_DisponibilidadeResponse?> GetFreelancer_DisponibilidadeById(int id)
        {
            var Disponibilidade = await _context.Freelancer_Disponibilidade.FindAsync(id);
            if (Disponibilidade == null)
            {
                return null;
            }
            return new Freelancer_DisponibilidadeResponse
            {
                id_disp = Disponibilidade.id_disp,
                id_freelancer = Disponibilidade.id_freelancer,
                dia_semana = Disponibilidade.dia_semana,
                manha = Disponibilidade.manha,
                tarde = Disponibilidade.tarde,
                noite = Disponibilidade.noite
            };
        }

        //Metodo para buscar todas as Freelancer_Disponibilidade
        public async Task<IEnumerable<Freelancer_DisponibilidadeResponse>> GetAllFreelancer_DisponibilidadesAsync()
        {
            var ExistingId = await _context.Freelancer_Disponibilidade.ToListAsync();
            if (ExistingId == null || ExistingId.Count == 0)
            {
                return null;
            }
            return ExistingId.Select(Disponibilidade => new Freelancer_DisponibilidadeResponse
            {
                id_disp = Disponibilidade.id_disp,
                id_freelancer = Disponibilidade.id_freelancer,
                dia_semana = Disponibilidade.dia_semana,
                manha = Disponibilidade.manha,
                tarde = Disponibilidade.tarde,
                noite = Disponibilidade.noite
            });
        }

        //Metodo para atualizar Freelancer_Disponibilidade por ID
        public async Task<bool> UpdateFreelancer_DisponibilidadeAsync(int id, UpdateFreelancer_DisponibilidadeRequest request)
        {
            var existingID = await _context.Freelancer_Disponibilidade.FindAsync(id);
            if (existingID == null)
            {
                return false;
            }

            // Atualiza os campos somente que os valores não forem nulos por meio de verificações lambda's
            if (request.dia_semana != null) existingID.dia_semana = request.dia_semana;
            if (request.manha != null) existingID.manha = request.manha;
            if (request.tarde != null) existingID.tarde = request.tarde;
            if (request.noite != null) existingID.noite = request.noite;

            _context.Freelancer_Disponibilidade.Update(existingID);
            await _context.SaveChangesAsync();

            return true;
        }

        //Metodo para deletar Freelancer_Disponibilidade por ID
        public async Task<bool> DeleteFreelancer_DisponibilidadeAsync(int id)
        {
            var existingID = await _context.Freelancer_Disponibilidade.FindAsync(id);
            if (existingID == null)
            {
                return false;
            }

            _context.Freelancer_Disponibilidade.Remove(existingID);
            await _context.SaveChangesAsync();

            return true;
        }
    }

}