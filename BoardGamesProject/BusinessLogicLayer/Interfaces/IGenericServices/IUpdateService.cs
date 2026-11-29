using BusinessLogicLayer.DTOs;

namespace BusinessLogicLayer.Interfaces.IGenericServices;

public interface IUpdateService<TDto> where TDto : class
{
    Task UpdateItemByIdAsync(int id, TDto dto);
}
