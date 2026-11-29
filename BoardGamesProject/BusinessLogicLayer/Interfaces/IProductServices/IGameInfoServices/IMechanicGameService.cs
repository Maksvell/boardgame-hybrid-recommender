using BusinessLogicLayer.DTOs.Mechanic;
using BusinessLogicLayer.Interfaces.IGenericServices;

namespace BusinessLogicLayer.Interfaces.IProductServices.IGameInfoServices;

public interface IMechanicGameService : IBaseService<MechanicGameDto, MechanicGameDto>
{
    Task AddRangeAsync(List<MechanicGameDto> mechanicGameDtos);
    Task DeleteItemAsync(MechanicGameDto mgDto);
}
