using System.ComponentModel.DataAnnotations;

namespace Frellas1.Models
{
    public class Login
    {
        [Key]
        public int id_login { get; set; }
        public string usuario { get; set; } = string.Empty;
        public string senha_hash { get; set; } = string.Empty;
        public string tipo_usuario { get; set; } = string.Empty;
        public int? id_empresa { get; set; }
        public int? id_freelancer { get; set; }
        public bool ativo { get; set; }
        public DateTime ultimo_acesso { get; set; }
    }
}