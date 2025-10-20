using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;
using System.Reflection;

namespace Frellas1.Models
{
    public enum dia_semana
    {
        dom,
        [EnumMember(Value = "seg")]
        seg,
        [EnumMember(Value = "ter")]
        ter,
        [EnumMember(Value = "qua")]
        qua,
        [EnumMember(Value = "qui")]
        qui,
        [EnumMember(Value = "sex")]
        sex,
        [EnumMember(Value = "sab")]
        sab
    }
    public class Freelancer_Disponibilidade
    {
        [Key]
        public int id_disp { get; set; }

        public int id_freelancer { get; set; }

        public dia_semana? dia_semana { get; set; }

        public bool? manha { get; set; }
        public bool? tarde { get; set; }
        public bool? noite { get; set; }
    }
}