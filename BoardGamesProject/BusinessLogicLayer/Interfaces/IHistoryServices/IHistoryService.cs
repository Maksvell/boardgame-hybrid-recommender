using BusinessLogicLayer.DTOs.History;
using BusinessLogicLayer.Interfaces.IGenericServices;
using DataAccessLayer.Entities;

namespace BusinessLogicLayer.Interfaces.IHistoryServices;

public interface IHistoryService : IBaseService<GetHistoryDto, SetHistoryDto>,
    IPaginationService<GetHistoryDto>
{
    Task DeleteRangeForProductAsync(int productId);
    Task AddRangeAsync(List<SetHistoryDto> historyDto);
}
