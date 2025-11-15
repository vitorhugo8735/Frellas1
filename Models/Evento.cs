using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Frellas1.Models
{

    public enum Status
    {
        aberto,
        andamento,
        finalizado,
        cancelado
    }

    public class Evento
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id_evento { get; set; }
        [ForeignKey("id_empresa")]
        public int id_empresa { get; set; }
        public string? nome_evento { get; set; }
        public string? descricao_evento { get; set; }
        public string? responsavel_nome { get; set; }
        public string? responsavel_tel { get; set; }
        public string? responsavel_email { get; set; }
        public decimal valor_total { get; set; }
        public DateTime data_evento { get; set; }
        public TimeSpan hora_inicio { get; set; }
        public TimeSpan hora_fim { get; set; }
        [Column(TypeName = "nvarchar(24)")]
        public Status status { get; set; }
        public string? cidade { get; set; }
        public string? estado { get; set; }
        public decimal valor { get; set; }
    }
}