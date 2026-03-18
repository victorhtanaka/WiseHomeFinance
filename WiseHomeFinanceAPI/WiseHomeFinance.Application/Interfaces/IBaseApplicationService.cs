namespace WiseHomeFinance.Application.Interfaces
{
    // Interface base da camada Application com operações CRUD comuns.
    // <typeparam name="TDto">Tipo de DTO manipulado pelo serviço.</typeparam>
    public interface IBaseApplicationService<TDto> where TDto : class
    {
        Task<TDto> Add(TDto dto);
        Task<TDto> Update(TDto dto);
        Task<IList<TDto>> GetAll();
        Task<IList<TDto>> GetAllIgnoreFilters();
        Task<TDto?> GetById(int id);
        Task<TDto?> Remove(int id);
    }
}
