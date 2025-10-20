using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Frellas1.Models
{
    public class Funcao
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id_funcao { get; set; }
        public string nome { get; set; }
        public string descricao { get; set; }
        public bool ativa { get; set; }
    }
}