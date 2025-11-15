namespace Frellas1.DTOs
{
    public class CreateFreelancerRequest
    {
        public string nome { get; set; } = string.Empty;
        public string telefone { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public DateTime data_nascimento { get; set; }
        public string endereco { get; set; } = string.Empty;
        public string cidade { get; set; } = string.Empty;
        public string estado { get; set; } = string.Empty;
        public string disponibilidade { get; set; } = string.Empty;
        public bool prefere_manha { get; set; } = false;
        public bool prefere_tarde { get; set; } = false;
        public bool prefere_noite { get; set; } = false;
        public bool ultima_hora { get; set; } = false;
    }

    public class FreelancerResponse
    {
        public int id_freelancer { get; set; }
        public string nome { get; set; } = string.Empty;
        public string telefone { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public DateTime data_nascimento { get; set; }
        public string endereco { get; set; } = string.Empty;
        public string cidade { get; set; } = string.Empty;
        public string estado { get; set; } = string.Empty;
        public string disponibilidade { get; set; } = string.Empty;
        public bool prefere_manha { get; set; }
        public bool prefere_tarde { get; set; }
        public bool prefere_noite { get; set; }
        public bool ultima_hora { get; set; }
        public decimal? avaliacao_media { get; set; }
        public DateTime data_cadastro { get; set; }
    }

    public class UpdateFreelancerRequest
    {
        public string? nome { get; set; }
        public string? telefone { get; set; }
        public string? email { get; set; }
        public DateTime? data_nascimento { get; set; }
        public string? endereco { get; set; }
        public string? cidade { get; set; }
        public string? estado { get; set; }
        public string? disponibilidade { get; set; }
        public bool? prefere_manha { get; set; }
        public bool? prefere_tarde { get; set; }
        public bool? prefere_noite { get; set; }
        public bool? ultima_hora { get; set; }
    }

    public class CreateFreelancerWithLoginRequest
    {
        // Dados do Login
        public string usuario { get; set; } = string.Empty;
        public string senha { get; set; } = string.Empty;

        // Dados do Freelancer
        public string nome { get; set; } = string.Empty;
        public string telefone { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public DateOnly data_nascimento { get; set; }
        public string endereco { get; set; } = string.Empty;
        public string cidade { get; set; } = string.Empty;
        public string estado { get; set; } = string.Empty;
        public int disponibilidade { get; set; } = 1;
        public string horarios { get; set; } = string.Empty;
        public bool ultima_hora { get; set; } = false;
    }

    public class FreelancerWithLoginResponse
    {
        // Dados do Login (sem senha)
        public int id_login { get; set; }
        public string usuario { get; set; } = string.Empty;
        public string tipo_usuario { get; set; } = "freelancer";
        public bool ativo { get; set; }

        // Dados do Freelancer
        public int id_freelancer { get; set; }
        public string nome { get; set; } = string.Empty;
        public string telefone { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public DateOnly data_nascimento { get; set; }
        public string endereco { get; set; } = string.Empty;
        public string cidade { get; set; } = string.Empty;
        public string estado { get; set; } = string.Empty;
        public int disponibilidade { get; set; }
        public string horarios { get; set; } = string.Empty;
        public bool ultima_hora { get; set; }
        public int avaliacao_media { get; set; }
        public DateOnly data_cadastro { get; set; }
        public DateOnly ultimo_acesso { get; set; }
    }

    public class FreelancerMinimalResponse
    {
        public int id_freelancer { get; set; }
        public string nome { get; set; } = string.Empty;
        public string cidade { get; set; } = string.Empty;
        public string estado { get; set; } = string.Empty;
        public decimal? avaliacao_media { get; set; }
    }
}