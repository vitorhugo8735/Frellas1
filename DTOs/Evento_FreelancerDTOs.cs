using Frellas1.Models;

namespace Frellas1.DTOs
{
    public class Evento_FreelancerDTOs
    {

    }

    public class CreateEvento_FreelancerRequest
    {
        public int id_evento_freelancer { get; set; }
        public int id_evento { get; set; }
        public int id_funcao { get; set; }
        public int id_evento_funcao { get; set; }
        public int id_freelancer { get; set; }
        public string status { get; set; }
        public decimal valor_pago { get; set; }
        public DateTime checkin { get; set; }
        public DateTime checkout { get; set; }
    }

    public class UpdateEvento_FreelancerRequest
    {
        public int id_evento_freelancer { get; set; }
        public int id_evento { get; set; }
        public int id_funcao { get; set; }
        public int id_evento_funcao { get; set; }
        public int id_freelancer { get; set; }
        public string status { get; set; }
        public decimal valor_pago { get; set; }
        public DateTime checkin { get; set; }
        public DateTime checkout { get; set; }
    }

    public class Evento_FreelancerResponse
    {
        public int id_evento_freelancer { get; set; }
        public int id_evento { get; set; }
        public int id_funcao { get; set; }
        public int id_evento_funcao { get; set; }
        public int id_freelancer { get; set; }
        public string status { get; set; }
        public decimal valor_pago { get; set; }
        public DateTime checkin { get; set; }
        public DateTime checkout { get; set; }
    }

    public class Evento_FreelancerVerificaCandidaturaoResponse
    {
        public int id_evento { get; set; }
        public int id_freelancer { get; set; }
        public bool possui_candidatura { get; set; }
    }
}