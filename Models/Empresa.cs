using System.ComponentModel.DataAnnotations;

namespace Frellas1.Models
{
    public class Empresa
    {
        [Key]
        public int id_empresa { get; set; }

        [Required]
        public required string razao_social { get; set; }

        public string? nome_fantasia { get; set; }

        [Required]
        public required string cnpj { get; set; }

        public string? endereco { get; set; }

        public string? cidade { get; set; }

        public string? estado { get; set; }

        public string? cep { get; set; }

        public string? telefone { get; set; }

        [Required]
        public required string email { get; set; }

        public DateTime data_cadastro { get; set; }
    }
}