using BusinessLogicLayer.DTOs.GameFile;
using BusinessLogicLayer.DTOs.GameInfo;
using BusinessLogicLayer.Interfaces.IGenericServices;

namespace BusinessLogicLayer.Interfaces.IProductServices.IGameInfoServices;

public interface IGameInfoService : IUpdateService<UpdateGameInfoDto>
{
    Task<GetGameInfoDto> GetItemByIdAsync(int id);
    Task<int?> GetIdByProductIdAsync(int productId);
    Task AddItemAsync(SetGameInfoDto gameInfoDto, int productId);
    Task DeleteItemByIdAsync(int id);
}