using AutoMapper;
using BusinessLogicLayer.DTOs.Category;
using BusinessLogicLayer.DTOs.Genre;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces.IProductServices.IGameInfoServices;
using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using DataAccessLayer.Interfaces;

namespace BusinessLogicLayer.Services.ProductServices.GameInfoServices;

public class GenreGameService(IUnitOfWork<DataContext> unitOfWork, IMapper mapper) : IGenreGameService
{
    private readonly IRepository<GenreGame> genreGameRepo = unitOfWork.GetRepository<GenreGame>(false);

    public async Task<GenreGameDto> GetItemByIdAsync(int id)
    {
        var genreGame = await genreGameRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(GenreGame));

        var genreGameDto = mapper.Map<GenreGameDto>(genreGame);

        return genreGameDto;
    }

    public async Task AddItemAsync(GenreGameDto genreGameDto)
    {
        var genreGame = mapper.Map<GenreGame>(genreGameDto);

        await genreGameRepo.AddAsync(genreGame);
    }

    public async Task AddRangeAsync(List<GenreGameDto> genreGameDtos)
    {
        var genreGames = mapper.Map<List<GenreGame>>(genreGameDtos);

        await genreGameRepo.AddRangeAsync(genreGames);
    }

    public async Task DeleteItemAsync(GenreGameDto ggDto)
    {
        var genreGame = await genreGameRepo.FirstOrDefaultAsync(x => x.GameInfoId == ggDto.GameInfoId
            && x.GenreId == ggDto.GenreId) ?? throw new ObjectNotFoundException(typeof(CategoryGame));

        await genreGameRepo.DeleteAsync(genreGame);
    }

    public async Task DeleteItemByIdAsync(int id)
    {
        var genreGame = await genreGameRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(GenreGame));

        await genreGameRepo.DeleteAsync(genreGame);
    }
}