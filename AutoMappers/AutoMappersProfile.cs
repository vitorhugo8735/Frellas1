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

            //DTO's Evento_Funcao
            CreateMap<CreateEvento_FuncaoRequest, Evento_Funcao>();
            CreateMap<Evento_Funcao, Evento_FuncaoResponse>();
            CreateMap<UpdateEvento_FuncaoRequest, Evento_Funcao>();

        }
    }
}