using Frellas1.Models;
using System.ComponentModel.DataAnnotations;

namespace Frellas1.DTOs
{
    public class CreateFreelancer_FuncaoRequest
    {
        public int id_freelancer_funcao { get; set; }

        public int id_freelancer { get; set; }

        public int id_funcao { get; set; }

        public nivel_proficiencia nivel_proficiencia { get; set; }

        public bool certificado { get; set; }

        public decimal valor_base { get; set; }

        [MaxLength(510)]
        public string observacoes { get; set; } = string.Empty;
    }

    public class UpdateFreelancer_FuncaoRequest
    {
        public int id_freelancer_funcao { get; set; }

        public int id_freelancer { get; set; }

        public int id_funcao { get; set; }

        public nivel_proficiencia nivel_proficiencia { get; set; }

        public bool certificado { get; set; }

        public decimal valor_base { get; set; }

        [MaxLength(510)]
        public string observacoes { get; set; } = string.Empty;
    }

    public class ResponseFreelancer_FuncaoRequest
    {
        public int id_freelancer_funcao { get; set; }

        public int id_freelancer { get; set; }

        public int id_funcao { get; set; }

        public nivel_proficiencia nivel_proficiencia { get; set; }

        public bool certificado { get; set; }

        public decimal valor_base { get; set; }

        [MaxLength(510)]
        public string observacoes { get; set; } = string.Empty;
    }
}