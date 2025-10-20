using Frellas1.Models;
using System.ComponentModel.DataAnnotations;

namespace Frellas1.DTOs
{
    public class Freelancer_DisponibilidadeDTOs
    {

    }

    public class CreateFreelancer_DisponibilidadeRequest
    {
        public int id_disp { get; set; }
        public int id_freelancer { get; set; }
        [Required]
        public dia_semana? dia_semana { get; set; }
        public bool? manha { get; set; }
        public bool? tarde { get; set; }
        public bool? noite { get; set; }
    }

    public class Freelancer_DisponibilidadeResponse
    {
        public int id_disp { get; set; }
        public int id_freelancer { get; set; }
        public dia_semana? dia_semana { get; set; }
        public bool? manha { get; set; }
        public bool? tarde { get; set; }
        public bool? noite { get; set; }
    }

    public class UpdateFreelancer_DisponibilidadeRequest
    {
        public int id_disp { get; set; }
        public int id_freelancer { get; set; }
        [Required]
        public dia_semana? dia_semana { get; set; }
        public bool? manha { get; set; }
        public bool? tarde { get; set; }
        public bool? noite { get; set; }
    }
}