using AutoMapper;
using WiseHomeFinance.Application.Dtos;
using WiseHomeFinance.Domain.Models;

namespace WiseHomeFinance.Application.Mappers
{
    // Perfis de mapeamento AutoMapper entre entidades de domínio e DTOs.
    // Aqui fica centralizada toda conversão de ida e volta usada pela camada Application.
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            // Mapeamento da base — campos de auditoria compartilhados
            CreateMap<BaseDTO, Base>().ReverseMap();

            // Pessoa
            CreateMap<PersonDTO, Person>().ReverseMap();

            // Categoria
            CreateMap<CategoryDTO, Category>().ReverseMap();

            // Transação — inclui campos de apoio para tela (nome da pessoa e descrição da categoria)
            CreateMap<TransactionDTO, Transaction>().ReverseMap()
                .ForMember(dest => dest.PersonName, opt => opt.MapFrom(src => src.Person != null ? src.Person.Name : string.Empty))
                .ForMember(dest => dest.CategoryDescription, opt => opt.MapFrom(src => src.Category != null ? src.Category.Description : string.Empty));
        }
    }
}
