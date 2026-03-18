using WiseHomeFinance.Domain.Exceptions;
using WiseHomeFinance.Infrastructure.Data.Interfaces;
using WiseHomeFinance.Services.Interfaces;

namespace WiseHomeFinance.Services
{
    // Serviço base da camada de domínio.
    // Encapsula operações CRUD genéricas delegando persistência ao repositório.
    public class BaseService<TEntity> : IBaseService<TEntity> where TEntity : class
    {
        protected readonly IBaseRepository<TEntity> Repository;

        public BaseService(IBaseRepository<TEntity> repository)
        {
            Repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        // Adiciona uma nova entidade após validação de nulo.
        public virtual async Task<TEntity> Add(TEntity entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            await Repository.Add(entity);
            return entity;
        }

        // Lista todas as entidades com os filtros padrão da camada de dados.
        public virtual async Task<IList<TEntity>> GetAll()
        {
            return await Repository.GetAll();
        }

        // Lista entidades ignorando filtros globais configurados no contexto.
        public virtual async Task<IList<TEntity>> GetAllIgnoreFilters()
        {
            return await Repository.GetAllIgnoreFilters();
        }

        // Busca uma entidade por identificador.
        public virtual async Task<TEntity?> GetById(int id)
        {
            if (id <= 0)
            {
                throw new ValidationException("Invalid ID provided.");
            }

            return await Repository.GetById(id);
        }

        // Remove uma entidade por identificador.
        public virtual async Task<TEntity?> Remove(int id)
        {
            if (id <= 0)
            {
                throw new ValidationException("Invalid ID provided.");
            }

            var entity = await Repository.Remove(id);
            return entity;
        }

        // Atualiza uma entidade existente.
        public virtual async Task<TEntity> Update(TEntity entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            await Repository.Update(entity);
            return entity;
        }
    }
}
