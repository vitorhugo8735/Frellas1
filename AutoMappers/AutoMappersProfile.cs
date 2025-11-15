using AutoMapper;
using Frellas1.Models;
using Frellas1.DTOs;

namespace Frellas1.AutoMappers
{
    public class AutoMappersProfile : Profile
    {
        public AutoMappersProfile()
        {
            //DTO's Freelancer 
            CreateMap<Freelancer, FreelancerResponse>().ReverseMap();

            //DTO's Login
            CreateMap<Login, LoginResponse>().ReverseMap();

            //DTO's Empresa
            CreateMap<CreateEmpresaRequest, Empresa>();
            CreateMap<Empresa, EmpresaResponse>();
            CreateMap<UpdateEmpresaRequest, Empresa>();

            //DTO's Evento
            CreateMap<CreateEventoRequest, Evento>();
            CreateMap<Evento, EventoResponse>();
            CreateMap<UpdateEventoRequest, Evento>();
            CreateMap<Evento, EventoSimpleResponse>();

            //DTO's Evento_Funcao
            CreateMap<CreateEvento_FuncaoRequest, Evento_Funcao>();
            CreateMap<Evento_Funcao, Evento_FuncaoResponse>();
            CreateMap<UpdateEvento_FuncaoRequest, Evento_Funcao>();

            // DTO Evento_Freelancer
            CreateMap<CreateEvento_FreelancerRequest, Evento_Freelancer>();
            CreateMap<Evento_Freelancer, Evento_FreelancerResponse>();
            CreateMap<UpdateEvento_FreelancerRequest, Evento_Freelancer>()
                // Não permitir que o AutoMapper sobrescreva a chave primária ou a FK/navegação.
                // O serviço deve validar e atribuir explicitamente essas propriedades.
                .ForMember(dest => dest.id_evento_freelancer, opt => opt.Ignore())
                .ForMember(dest => dest.id_evento, opt => opt.Ignore())
                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}