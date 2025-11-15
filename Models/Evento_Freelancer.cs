using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Frellas1.Models
{
    public class Evento_Freelancer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id_evento_freelancer { get; set; }

        public int id_evento { get; set; }

        public int id_funcao { get; set; }

        public int id_evento_funcao { get; set; }

        public int id_freelancer { get; set; }

        public string? status { get; set; }

        public decimal valor_pago { get; set; }

        public DateTime? checkin { get; set; }

        public DateTime? checkout { get; set; }
    }
}