using AutoMapper;
using BusinessLogicLayer.DTOs.Category;
using BusinessLogicLayer.DTOs.Theme;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces.IProductServices.IGameInfoServices;
using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using DataAccessLayer.Interfaces;

namespace BusinessLogicLayer.Services.ProductServices.GameInfoServices;

public class CategoryGameService(IUnitOfWork<DataContext> unitOfWork, IMapper mapper) : ICategoryGameService
{
    private readonly IRepository<CategoryGame> categoryGameRepo = unitOfWork.GetRepository<CategoryGame>(false);

    public async Task<CategoryGameDto> GetItemByIdAsync(int id)
    {
        var categoryGame = await categoryGameRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(CategoryGame));

        var categoryGameDto = mapper.Map<CategoryGameDto>(categoryGame);

        return categoryGameDto;
    }

    public async Task AddItemAsync(CategoryGameDto categoryGameDto)
    {
        var categoryGame = mapper.Map<CategoryGame>(categoryGameDto);

        await categoryGameRepo.AddAsync(categoryGame);
    }

    public async Task AddRangeAsync(List<CategoryGameDto> categoryGameDtos)
    {
        var categoryGames = mapper.Map<List<CategoryGame>>(categoryGameDtos);

        await categoryGameRepo.AddRangeAsync(categoryGames);
    }

    public async Task DeleteItemAsync(CategoryGameDto tpDto)
    {
        var categoryGame = await categoryGameRepo.FirstOrDefaultAsync(x => x.GameInfoId == tpDto.GameInfoId
            && x.CategoryId == tpDto.CategoryId) ?? throw new ObjectNotFoundException(typeof(CategoryGame));

        await categoryGameRepo.DeleteAsync(categoryGame);
    }

    public async Task DeleteItemByIdAsync(int id)
    {
        var categoryGame = await categoryGameRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(CategoryGame));

        await categoryGameRepo.DeleteAsync(categoryGame);
    }
}