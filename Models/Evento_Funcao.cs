using System.ComponentModel.DataAnnotations;

namespace Frellas1.Models
{
    public class Evento_Funcao
    {
        [Key]
        public int id_evento_funcao { get; set; }

        public int id_evento { get; set; }

        public int id_funcao { get; set; }

        public int quantidade { get; set; }
    }
}