namespace Frellas1.DTOs
{
    public class CreateLoginRequest
    {
        public string usuario { get; set; } = string.Empty;
        public string senha { get; set; } = string.Empty;  // Senha normal (não hash)
        public string tipo_usuario { get; set; } = string.Empty;
        public int? id_empresa { get; set; }
        public int? id_freelancer { get; set; }
        public bool ativo { get; set; } = true;
    }

    public class AuthenticateRequest
    {
        public string Usuario { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;  // Senha normal (não hash)
    }

    public class LoginResponse
    {
        public int id_login { get; set; }
        public string usuario { get; set; } = string.Empty;
        public string tipo_usuario { get; set; } = string.Empty;
        public int? id_empresa { get; set; }
        public int? id_freelancer { get; set; }
        public bool ativo { get; set; }
        public DateTime ultimo_acesso { get; set; }
        // Nota: senha_hash NÃO é retornada por segurança
    }
}