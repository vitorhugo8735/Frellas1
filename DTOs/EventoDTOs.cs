using Frellas1.Models;

namespace Frellas1.DTOs
{
    public class EventoDTOs
    {

    }

    public class CreateEventoRequest
    {
        public int id_evento { get; set; }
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
        public Status status { get; set; }
        public string? cidade { get; set; }
        public string? estado { get; set; }
        public decimal valor { get; set; }
    }

    public class UpdateEventoRequest
    {
        public int? id_empresa { get; set; }
        public string? nome_evento { get; set; }
        public string? descricao_evento { get; set; }
        public string? responsavel_nome { get; set; }
        public string? responsavel_tel { get; set; }
        public string? responsavel_email { get; set; }
        public decimal? valor_total { get; set; }
        public DateTime? data_evento { get; set; }
        public TimeSpan? hora_inicio { get; set; }
        public TimeSpan? hora_fim { get; set; }
        public Status? status { get; set; }
        public string? cidade { get; set; }
        public string? estado { get; set; }
        public decimal? valor { get; set; }
    }

    public class EventoResponse
    {
        public int id_evento { get; set; }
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
        public DateTime data_cadastro { get; set; }
        public Status status { get; set; }
        public string? cidade { get; set; }
        public string? estado { get; set; }
        public decimal valor { get; set; }
    }

    public class EventoSimpleResponse
    {
        public int id_evento { get; set; }
        public int id_empresa { get; set; }
        public string? nome_evento { get; set; }
        public DateTime data_evento { get; set; }
        public Status status { get; set; }
    }
}