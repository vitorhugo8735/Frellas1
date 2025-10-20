using Frellas1.Models;
using Frellas1.Data;


namespace Frellas1.DTOs
{
    public class FuncaoDTOs
    {
    }

    public class CreateFuncaoRequest
    {
        public string nome { get; set; }
        public string descricao { get; set; }
        public bool ativa { get; set; }
    }

    public class UpdateFuncaoRequest
    {
        public string nome { get; set; }
        public string descricao { get; set; }
        public bool ativa { get; set; }
    }

    public class ReponseFuncaoRequest
    {
        public int id_funcao { get; set; }
        public string nome { get; set; }
        public string descricao { get; set; }
        public bool ativa { get; set; }
    }
}