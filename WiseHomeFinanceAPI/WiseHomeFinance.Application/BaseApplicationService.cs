using AutoMapper;
using WiseHomeFinance.Application.Dtos;
using WiseHomeFinance.Application.Interfaces;
using WiseHomeFinance.Domain.Exceptions;
using WiseHomeFinance.Services.Interfaces;

namespace WiseHomeFinance.Application
{
    // Serviço base da camada Application.
    // Concentra operações CRUD comuns e faz a conversão entre DTO e entidade de domínio.
    // // <typeparam name="TEntity">Tipo da entidade de domínio.</typeparam>
    // <typeparam name="TDto">Tipo do DTO exposto para API.</typeparam>
    public class BaseApplicationService<TEntity, TDto> : IBaseApplicationService<TDto> 
        where TEntity : class 
        where TDto : BaseDTO
    {
        protected readonly IMapper Mapper;
        protected readonly IBaseService<TEntity> Service;

        public BaseApplicationService(IMapper mapper, IBaseService<TEntity> service)
        {
            Mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            Service = service ?? throw new ArgumentNullException(nameof(service));
        }

        // Cria um novo registro convertendo DTO para entidade e retornando o DTO persistido.
        public virtual async Task<TDto> Add(TDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var entity = Mapper.Map<TEntity>(dto);
            await Service.Add(entity);
            return Mapper.Map<TDto>(entity);
        }

        // Lista todos os registros com os filtros padrão aplicados na camada de dados.
        public virtual async Task<IList<TDto>> GetAll()
        {
            var entities = await Service.GetAll();
            return Mapper.Map<IList<TDto>>(entities);
        }

        // Busca um registro pelo identificador.
        public virtual async Task<TDto?> GetById(int id)
        {
            if (id <= 0)
            {
                throw new ValidationException("Invalid ID provided.");
            }

            var entity = await Service.GetById(id);
            return entity != null ? Mapper.Map<TDto>(entity) : null;
        }

        // Remove um registro pelo identificador e retorna o item removido quando existir.
        public virtual async Task<TDto?> Remove(int id)
        {
            if (id <= 0)
            {
                throw new ValidationException("Invalid ID provided.");
            }

            var entity = await Service.Remove(id);
            return entity != null ? Mapper.Map<TDto>(entity) : null;
        }

        // Atualiza um registro existente.
        // Primeiro valida o identificador e existência do registro para evitar atualização órfã.
        public virtual async Task<TDto> Update(TDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            if (dto.Id <= 0)
            {
                throw new ValidationException("Invalid ID provided for update.");
            }

            var entity = await Service.GetById(dto.Id);
            if (entity == null)
            {
                throw new EntityNotFoundException(typeof(TEntity).Name, dto.Id);
            }

            Mapper.Map(dto, entity);
            await Service.Update(entity);

            return Mapper.Map<TDto>(entity);
        }

        // Lista todos os registros ignorando filtros globais configurados no repositório.
        public virtual async Task<IList<TDto>> GetAllIgnoreFilters()
        {
            var entities = await Service.GetAllIgnoreFilters();
            return Mapper.Map<IList<TDto>>(entities);
        }
    }
}
