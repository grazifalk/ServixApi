using AutoMapper;
using Servix.Application.DTOs;
using ServixApi.Domain.Entites;

namespace Servix.Application.Mappings;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<Servico, ServicoDto>().ReverseMap();
        CreateMap<Tecnico, TecnicoDto>().ReverseMap();
        CreateMap<Cliente, ClienteDto>().ReverseMap();
        CreateMap<Ordem, OrdemDto>().ReverseMap();
        CreateMap<LogAlteracaoStatus, LogAlteracaoStatusDto>().ReverseMap();
    }
}
