using AutoMapper;
using BusinessLogicLayer.DTOs.Category;
using BusinessLogicLayer.DTOs.GameFile;
using BusinessLogicLayer.DTOs.GameInfo;
using BusinessLogicLayer.DTOs.Genre;
using BusinessLogicLayer.DTOs.Mechanic;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces.IProductServices.IGameInfoServices;
using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using DataAccessLayer.Interfaces;

namespace BusinessLogicLayer.Services.ProductServices.GameInfoServices;

public class GameInfoService(IUnitOfWork<DataContext> unitOfWork, IMapper mapper,
    IGenreGameService genreGameService, ICategoryGameService categoryGameService,
    IMechanicGameService mechanicGameService) : IGameInfoService
{
    private readonly IRepository<GameInfo> gameInfoRepo = unitOfWork.GetRepository<GameInfo>(false);

    #region *** Get methods ***

    public async Task<GetGameInfoDto> GetItemByIdAsync(int id)
    {
        var gameInfo = await gameInfoRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(GameInfo));

        var gameInfoDto = mapper.Map<GetGameInfoDto>(gameInfo);

        return gameInfoDto;
    }

    public async Task<int?> GetIdByProductIdAsync(int productId)
    {
        return (await gameInfoRepo.FirstOrDefaultAsync(x => x.ProductId == productId))?.Id;
    }

    #endregion

    #region *** Main methods ***

    public async Task AddItemAsync(SetGameInfoDto gameInfoDto, int productId)
    {
        var gameInfo = mapper.Map<GameInfo>(gameInfoDto);

        gameInfo.ProductId = productId;

        var result = await gameInfoRepo.AddAsync(gameInfo);

        if (gameInfoDto.GenreIds != null)
        {
            List<GenreGameDto> genreGames = [];
            foreach (int id in gameInfoDto.GenreIds)
            {
                var genreProductDto = new GenreGameDto
                {
                    GameInfoId = result.Id,
                    GenreId = id
                };
                genreGames.Add(genreProductDto);
            }
            await genreGameService.AddRangeAsync(genreGames);
        }

        if (gameInfoDto.CategoryIds != null)
        {
            List<CategoryGameDto> categoryGames = [];
            foreach (int id in gameInfoDto.CategoryIds)
            {
                var categoryProductDto = new CategoryGameDto
                {
                    GameInfoId = result.Id,
                    CategoryId = id
                };
                categoryGames.Add(categoryProductDto);
            }
            await categoryGameService.AddRangeAsync(categoryGames);
        }

        if (gameInfoDto.MechanicIds != null)
        {
            var mechanicGames = gameInfoDto.MechanicIds
                .Select(id => new MechanicGameDto { GameInfoId = result.Id, MechanicId = id })
                .ToList();
            await mechanicGameService.AddRangeAsync(mechanicGames);
        }
    }

    public async Task UpdateItemByIdAsync(int id, UpdateGameInfoDto gameInfoDto)
    {
        var gameInfo = await gameInfoRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(GameInfo));

        mapper.Map(gameInfoDto, gameInfo);

        await gameInfoRepo.UpdateAsync(gameInfo);
    }

    public async Task DeleteItemByIdAsync(int id)
    {
        var gameInfo = await gameInfoRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(GameInfo));

        await gameInfoRepo.DeleteAsync(gameInfo);
    }

    #endregion
}