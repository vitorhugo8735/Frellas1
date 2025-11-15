using Frellas1.Data;
using Frellas1.Models;
using Frellas1.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Frellas1.Services
{
    public record FreelancerValidationResult(bool IsValid, string[] Errors);

    public interface IFreelancerService
    {
        Task<FreelancerResponse> CreateFreelancerAsync(CreateFreelancerRequest request);
        Task<FreelancerResponse?> GetFreelancerByIdAsync(int id);
        Task<FreelancerResponse?> UpdateFreelancerAsync(int id, UpdateFreelancerRequest request);
        Task<bool> DeleteFreelancerAsync(int id);
        Task<IEnumerable<FreelancerResponse>> GetAllFreelancersAsync();
        Task<FreelancerResponse?> GetFreelancerByEmailAsync(string email);
        Task<FreelancerValidationResult> ValidateFreelancerDataAsync(CreateFreelancerRequest request);
        Task<FreelancerMinimalResponse?> GetFreelancerMinimalByIdAsync(int id);
    }

    public class FreelancerService : IFreelancerService
    {
        private readonly AppDBContext _context;

        public FreelancerService(AppDBContext context)
        {
            _context = context;
        }
        
        //Metodo para criar freelancer
        public async Task<FreelancerResponse> CreateFreelancerAsync(CreateFreelancerRequest request)
        {
            // Validações de negócio
            if (await EmailAlreadyExistsAsync(request.email))
            {
                throw new InvalidOperationException("Email já está em uso");
            }

            // Criar entidade Freelancer
            var freelancer = new Freelancer
            {
                nome = request.nome,
                telefone = request.telefone,
                email = request.email,
                data_nascimento = request.data_nascimento,
                endereco = request.endereco,
                cidade = request.cidade,
                estado = request.estado,
                disponibilidade = request.disponibilidade,
                prefere_manha = request.prefere_manha,
                prefere_tarde = request.prefere_tarde,
                prefere_noite = request.prefere_noite,
                ultima_hora = request.ultima_hora,
                avaliacao_media = null,
                data_cadastro = DateTime.Now
            };

            _context.Freelancers.Add(freelancer);
            await _context.SaveChangesAsync();

            return MapToResponse(freelancer);
        }

        //Metodo para buscar freelancer por id
        public async Task<FreelancerResponse?> GetFreelancerByIdAsync(int id)
        {
            var freelancer = await _context.Freelancers.FindAsync(id);

            if (freelancer == null)
                return null;

            return MapToResponse(freelancer);
        }

        //Metodo para atualizar freelancer
        public async Task<FreelancerResponse?> UpdateFreelancerAsync(int id, UpdateFreelancerRequest request)
        {
            var freelancer = await _context.Freelancers.FindAsync(id);
            if (freelancer == null)
                return null;

            // Atualizar apenas campos fornecidos
            if (request.nome != null)
                freelancer.nome = request.nome;

            if (request.telefone != null)
                freelancer.telefone = request.telefone;

            if (request.email != null)
            {
                // Verificar se email já existe (diferente do atual)
                if (await _context.Freelancers.AnyAsync(f => f.email == request.email && f.id_freelancer != id))
                {
                    throw new InvalidOperationException("Email já está em uso");
                }
                freelancer.email = request.email;
            }

            if (request.data_nascimento.HasValue)
                freelancer.data_nascimento = request.data_nascimento.Value;

            if (request.endereco != null)
                freelancer.endereco = request.endereco;

            if (request.cidade != null)
                freelancer.cidade = request.cidade;

            if (request.estado != null)
                freelancer.estado = request.estado;

            if (request.disponibilidade != null)
                freelancer.disponibilidade = request.disponibilidade;

            if (request.prefere_manha.HasValue)
                freelancer.prefere_manha = request.prefere_manha.Value;

            if (request.prefere_tarde.HasValue)
                freelancer.prefere_tarde = request.prefere_tarde.Value;

            if (request.prefere_noite.HasValue)
                freelancer.prefere_noite = request.prefere_noite.Value;

            if (request.ultima_hora.HasValue)
                freelancer.ultima_hora = request.ultima_hora.Value;

            await _context.SaveChangesAsync();
            return MapToResponse(freelancer);
        }

//Metodo para deletar freelancer por id
        public async Task<bool> DeleteFreelancerAsync(int id)
        {
            var freelancer = await _context.Freelancers.FindAsync(id);
            if (freelancer == null)
            {
                return false;
            }

            _context.Freelancers.Remove(freelancer);
            await _context.SaveChangesAsync();
            return true;
        }

        //Metodo para listar todos os freelancers
        public async Task<IEnumerable<FreelancerResponse>> GetAllFreelancersAsync()
        {
            var freelancers = await _context.Freelancers.ToListAsync();
            return freelancers.Select(MapToResponse);
        }

        //Metodo para buscar freelancer por email
        public async Task<FreelancerResponse?> GetFreelancerByEmailAsync(string email)
        {
            var freelancer = await _context.Freelancers
                .FirstOrDefaultAsync(f => f.email == email);

            if (freelancer == null)
                return null;

            return MapToResponse(freelancer);
        }

        //Metodo para validar dados do freelancer
        public Task<FreelancerValidationResult> ValidateFreelancerDataAsync(CreateFreelancerRequest request)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(request.nome) || request.nome.Length < 2)
                errors.Add("Nome deve conter pelo menos 2 caracteres.");

            if (string.IsNullOrWhiteSpace(request.email) || !IsValidEmail(request.email))
                errors.Add("Email inválido.");

            if (string.IsNullOrWhiteSpace(request.telefone))
                errors.Add("Telefone é obrigatório.");

            if (request.data_nascimento > DateTime.Now.AddYears(-16))
                errors.Add("Freelancer deve ter pelo menos 16 anos.");

            return Task.FromResult(new FreelancerValidationResult(errors.Count == 0, errors.ToArray()));
        }

        //Metodo para verificar se email ja existe
        private async Task<bool> EmailAlreadyExistsAsync(string email)
        {
            return await _context.Freelancers.AnyAsync(f => f.email == email);
        }

        //Metodo para validar email
        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        //Mapeamento de Freelancer para FreelancerResponse
        private static FreelancerResponse MapToResponse(Freelancer freelancer)
        {
            return new FreelancerResponse
            {
                id_freelancer = freelancer.id_freelancer,
                nome = freelancer.nome,
                telefone = freelancer.telefone,
                email = freelancer.email,
                data_nascimento = freelancer.data_nascimento,
                endereco = freelancer.endereco,
                cidade = freelancer.cidade,
                estado = freelancer.estado,
                disponibilidade = freelancer.disponibilidade,
                prefere_manha = freelancer.prefere_manha,
                prefere_tarde = freelancer.prefere_tarde,
                prefere_noite = freelancer.prefere_noite,
                ultima_hora = freelancer.ultima_hora,
                avaliacao_media = freelancer.avaliacao_media,
                data_cadastro = freelancer.data_cadastro
            };
        }

        //Novo metodo para obter dados minimais do freelancer
        public async Task<FreelancerMinimalResponse?> GetFreelancerMinimalByIdAsync(int id)
        {
            var freelancer = await _context.Freelancers.FindAsync(id);

            if (freelancer == null)
                return null;

            return new FreelancerMinimalResponse
            {
                id_freelancer = freelancer.id_freelancer,
                nome = freelancer.nome,
                cidade = freelancer.cidade,
                estado = freelancer.estado,
                avaliacao_media = freelancer.avaliacao_media
            };
        }
    }
}