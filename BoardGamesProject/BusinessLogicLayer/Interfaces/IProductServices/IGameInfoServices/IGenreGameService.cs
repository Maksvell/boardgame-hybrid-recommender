using BusinessLogicLayer.DTOs.Category;
using BusinessLogicLayer.DTOs.Genre;
using BusinessLogicLayer.Interfaces.IGenericServices;

namespace BusinessLogicLayer.Interfaces.IProductServices.IGameInfoServices;

public interface IGenreGameService : IBaseService<GenreGameDto, GenreGameDto>
{
    Task AddRangeAsync(List<GenreGameDto> genreProductDtos);
    Task DeleteItemAsync(GenreGameDto ggDto);
}