

namespace Frellas1.DTOs
{
    public class Evento_FuncaoDTOs
    {

    }

    public class CreateEvento_FuncaoRequest
    {
        public int id_evento { get; set; }
        public int id_funcao { get; set; }
        public int quantidade { get; set; }
    }

    public class UpdateEvento_FuncaoRequest
    {
        public int? id_evento { get; set; }
        public int? id_funcao { get; set; }
        public int? quantidade { get; set; }
    }

    public class Evento_FuncaoResponse
    {
        public int id_evento_funcao { get; set; }
        public int id_evento { get; set; }
        public int id_funcao { get; set; }
        public int quantidade { get; set; }
        public DateTime data_cadastro { get; set; }
    }
}