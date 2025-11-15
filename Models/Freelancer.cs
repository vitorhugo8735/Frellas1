using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Frellas1.Models
{
    public class Freelancer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id_freelancer { get; set; }
        public string nome { get; set; } = string.Empty;
        public string telefone { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public DateTime data_nascimento { get; set; }
        public string endereco { get; set; } = string.Empty;
        public string cidade { get; set; } = string.Empty;
        public string estado { get; set; } = string.Empty;

        // Campos do schema real
        public string disponibilidade { get; set; } = string.Empty;
        public bool prefere_manha { get; set; } = false;
        public bool prefere_tarde { get; set; } = false;
        public bool prefere_noite { get; set; } = false;
        public bool ultima_hora { get; set; } = false;
        public decimal? avaliacao_media { get; set; }
        public DateTime data_cadastro { get; set; }
    }
}