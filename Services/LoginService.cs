using Frellas1.Data;
using Frellas1.Models;
using Frellas1.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Frellas1.Services
{
    public interface ILoginService
    {
        Task<LoginResponse?> AuthenticateAsync(string usuario, string senha);
        Task<LoginResponse> CreateLoginAsync(CreateLoginRequest request);
        Task<LoginResponse?> GetLoginByIdAsync(int id);
        Task<bool> ValidateLoginDataAsync(CreateLoginRequest request);
        Task<bool> DeleteLoginAsync(int id);
        Task<LoginResponse?> UpdateLoginAsync(int id, CreateLoginRequest request);
    }

    public class LoginService : ILoginService
    {
        private readonly AppDBContext _context;
        private readonly IPasswordHashService _passwordHashService;
        //Metodo construtor
        public LoginService(AppDBContext context, IPasswordHashService passwordHashService)
        {
            _context = context;
            _passwordHashService = passwordHashService;
        }
        //Metodo para autenticar login
        public async Task<LoginResponse?> AuthenticateAsync(string usuario, string senha)
        {
            // Buscar usuário pelo nome
            var login = await _context.Logins
                .FirstOrDefaultAsync(u => u.usuario == usuario && u.ativo);

            if (login == null)
                return null;

            // Verificar se a senha (em texto) bate com o hash armazenado
            if (!_passwordHashService.VerifyPassword(senha, login.senha_hash))
                return null;

            // Atualizar último acesso
            login.ultimo_acesso = DateTime.Now;
            await _context.SaveChangesAsync();

            // Retornar dados sem o hash da senha
            return new LoginResponse
            {
                id_login = login.id_login,
                usuario = login.usuario,
                tipo_usuario = login.tipo_usuario,
                id_empresa = login.id_empresa,
                id_freelancer = login.id_freelancer,
                ativo = login.ativo,
                ultimo_acesso = login.ultimo_acesso
            };
        }
        //Metodo para criar login
        public async Task<LoginResponse> CreateLoginAsync(CreateLoginRequest request)
        {
            // Validações de negócio
            if (await UserAlreadyExistsAsync(request.usuario))
            {
                throw new InvalidOperationException("Usuário já existe");
            }

            // Criar hash da senha
            string senhaHash = _passwordHashService.HashPassword(request.senha);

            // Criar entidade Login com senha hasheada
            var login = new Login
            {
                usuario = request.usuario,
                senha_hash = senhaHash,  // Armazenar APENAS o hash
                tipo_usuario = request.tipo_usuario,
                // Aplicar regra da constraint: se freelancer, id_empresa = NULL
                id_empresa = (request.tipo_usuario == "freelancer") ? null : request.id_empresa,
                id_freelancer = (request.tipo_usuario == "empresa") ? null : request.id_freelancer,
                ativo = request.ativo,
                ultimo_acesso = DateTime.Now
            };

            _context.Logins.Add(login);
            await _context.SaveChangesAsync();

            // Retornar dados sem o hash da senha
            return new LoginResponse
            {
                id_login = login.id_login,
                usuario = login.usuario,
                tipo_usuario = login.tipo_usuario,
                id_empresa = login.id_empresa,
                id_freelancer = login.id_freelancer,
                ativo = login.ativo,
                ultimo_acesso = login.ultimo_acesso
            };
        }
        //Metodo para buscar login por ID
        public async Task<LoginResponse?> GetLoginByIdAsync(int id)
        {
            var login = await _context.Logins.FindAsync(id);

            if (login == null)
                return null;

            // Retornar dados sem o hash da senha
            return new LoginResponse
            {
                id_login = login.id_login,
                usuario = login.usuario,
                tipo_usuario = login.tipo_usuario,
                id_empresa = login.id_empresa,
                id_freelancer = login.id_freelancer,
                ativo = login.ativo,
                ultimo_acesso = login.ultimo_acesso
            };
        }
        //Metodo para validar dados de login
        public Task<bool> ValidateLoginDataAsync(CreateLoginRequest request)
        {

            if (string.IsNullOrEmpty(request.usuario) || request.usuario.Length < 3)
                return Task.FromResult(false);

            if (string.IsNullOrEmpty(request.senha) || request.senha.Length < 6)
                return Task.FromResult(false);

            if (string.IsNullOrEmpty(request.tipo_usuario))
                return Task.FromResult(false);

            return Task.FromResult(true);
        }

        //Metodo para verificar se o usuario ja existe
        private async Task<bool> UserAlreadyExistsAsync(string usuario)
        {
            return await _context.Logins.AnyAsync(l => l.usuario == usuario);
        }

        //Metodo para deletar login por ID
        public async Task<bool> DeleteLoginAsync(int id)
        {
            var login = await _context.Logins.FindAsync(id);
            if (login == null)
            {
                // Login não encontrado
                return false;
            }

            _context.Logins.Remove(login);
            await _context.SaveChangesAsync();
            // Operação bem-sucedida
            return true;
        }
        //Metodo para atualizar login
        public async Task<LoginResponse?> UpdateLoginAsync(int id, CreateLoginRequest request)
        {
            var login = await _context.Logins.FindAsync(id);
            if (login == null)
            {
                // Login não encontrado
                return null;
            }

            // Atualizar campos (exceto senha, que deve ser atualizada via método específico)
            login.usuario = request.usuario;
            login.tipo_usuario = request.tipo_usuario;
            login.id_empresa = (request.tipo_usuario == "freelancer") ? null : request.id_empresa;
            login.id_freelancer = (request.tipo_usuario == "empresa") ? null : request.id_freelancer;
            login.ativo = request.ativo;

            // Se a senha foi fornecida, atualizar o hash
            if (!string.IsNullOrEmpty(request.senha))
            {
                login.senha_hash = _passwordHashService.HashPassword(request.senha);
            }

            await _context.SaveChangesAsync();

            // Retornar dados sem o hash da senha
            return new LoginResponse
            {
                id_login = login.id_login,
                usuario = login.usuario,
                tipo_usuario = login.tipo_usuario,
                id_empresa = login.id_empresa,
                id_freelancer = login.id_freelancer,
                ativo = login.ativo,
                ultimo_acesso = login.ultimo_acesso
            };
        }
    }
}