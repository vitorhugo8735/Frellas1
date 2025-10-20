using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Frellas1.Models
{
    public enum nivel_proficiencia : byte
    {
        Iniciante,
        Intermediario,
        Avancado,
        Especialista
    }
    public class Freelancer_Funcao
    {
        [Key]
        public int id_freelancer_funcao { get; set; }

        [Required]
        public int id_freelancer { get; set; }

        [Required]
        public int id_funcao { get; set; }

        public nivel_proficiencia nivel_proficiencia { get; set; }

        public bool certificado { get; set; }

        public decimal valor_base { get; set; }

        [MaxLength(510)]
        public string observacoes { get; set; } = string.Empty;
    }
}