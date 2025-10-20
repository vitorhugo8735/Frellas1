using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Frellas1.DTOs
{
    public class EmpresaDTOs
    {

    }

    public class CreateEmpresaRequest
    {
        public string razao_social { get; set; } = string.Empty;
        public string nome_fantasia { get; set; } = string.Empty;
        public string cnpj { get; set; } = string.Empty;
        public string endereco { get; set; } = string.Empty;
        public string cidade { get; set; } = string.Empty;
        public string estado { get; set; } = string.Empty;
        public string cep { get; set; } = string.Empty;
        public string telefone { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
    }

    public class UpdateEmpresaRequest
    {
        public string? razao_social { get; set; }
        public string? nome_fantasia { get; set; }
        public string? endereco { get; set; }
        public string? cidade { get; set; }
        public string? estado { get; set; }
        public string? cep { get; set; }
        public string? telefone { get; set; }
        public string? email { get; set; }
    }

    public class EmpresaResponse
    {
        public int id_empresa { get; set; }
        public string razao_social { get; set; } = string.Empty;
        public string nome_fantasia { get; set; } = string.Empty;
        public string cnpj { get; set; } = string.Empty;
        public string endereco { get; set; } = string.Empty;
        public string cidade { get; set; } = string.Empty;
        public string estado { get; set; } = string.Empty;
        public string cep { get; set; } = string.Empty;
        public string telefone { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public DateTime data_cadastro { get; set; }
    }
}