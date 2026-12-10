namespace MovieStoreApi.Services
{
    public interface ICrudService<TDto, TInsertDto, TUpdateDto>
    {
        Task<IEnumerable<TDto>> Get();
        Task<TDto?> GetById(int id);
        Task<TDto> Add(TInsertDto insertDto);
        Task<TDto?> Update(int id, TUpdateDto updateDto);
        Task<TDto?> Delete(int id);
    }
}
