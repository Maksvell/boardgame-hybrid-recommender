using AutoMapper;
using BusinessLogicLayer.DTOs.Mechanic;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces.IProductServices.IGameInfoServices;
using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using DataAccessLayer.Interfaces;

namespace BusinessLogicLayer.Services.ProductServices.GameInfoServices;

public class MechanicGameService(IUnitOfWork<DataContext> unitOfWork, IMapper mapper) : IMechanicGameService
{
    private readonly IRepository<MechanicGame> mechanicGameRepo = unitOfWork.GetRepository<MechanicGame>(false);

    public async Task<MechanicGameDto> GetItemByIdAsync(int id)
    {
        var mechanicGame = await mechanicGameRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(MechanicGame));

        return mapper.Map<MechanicGameDto>(mechanicGame);
    }

    public async Task AddItemAsync(MechanicGameDto mechanicGameDto)
    {
        var mechanicGame = mapper.Map<MechanicGame>(mechanicGameDto);

        await mechanicGameRepo.AddAsync(mechanicGame);
    }

    public async Task AddRangeAsync(List<MechanicGameDto> mechanicGameDtos)
    {
        var mechanicGames = mapper.Map<List<MechanicGame>>(mechanicGameDtos);

        await mechanicGameRepo.AddRangeAsync(mechanicGames);
    }

    public async Task DeleteItemAsync(MechanicGameDto mgDto)
    {
        var mechanicGame = await mechanicGameRepo.FirstOrDefaultAsync(x => x.GameInfoId == mgDto.GameInfoId
            && x.MechanicId == mgDto.MechanicId) ?? throw new ObjectNotFoundException(typeof(MechanicGame));

        await mechanicGameRepo.DeleteAsync(mechanicGame);
    }

    public async Task DeleteItemByIdAsync(int id)
    {
        var mechanicGame = await mechanicGameRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(MechanicGame));

        await mechanicGameRepo.DeleteAsync(mechanicGame);
    }
}
