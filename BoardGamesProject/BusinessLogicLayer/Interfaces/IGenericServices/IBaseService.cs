namespace BusinessLogicLayer.Interfaces.IGenericServices;

public interface IBaseService<TGetDto, TSetDto>
    where TGetDto : class
    where TSetDto : class
{
    Task<TGetDto> GetItemByIdAsync(int id);
    Task AddItemAsync(TSetDto dto);
    Task DeleteItemByIdAsync(int id);
}