using AutoMapper;
using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using DataAccessLayer.Helpers;
using DataAccessLayer.Interfaces;
using BusinessLogicLayer.DTOs.Genre;
using BusinessLogicLayer.Interfaces.IProductServices.ITypesServices;
using BusinessLogicLayer.Exceptions;

namespace BusinessLogicLayer.Services.ProductServices.TypesServices;

public class GenreService(IUnitOfWork<DataContext> unitOfWork, IMapper mapper) : IGenreService
{
    private readonly IRepository<Genre> genreRepo = unitOfWork.GetRepository<Genre>(false);

    public async Task<PagedList<GetGenreDto>> GetPaginatedItemsAsync(PaginationParams paginationParams)
    {
        var genres = await genreRepo.GetPaginatedDataAsync(paginationParams);

        var genreDtos = mapper.Map<PagedList<GetGenreDto>>(genres);

        return genreDtos;
    }

    public async Task<GetGenreDto> GetItemByIdAsync(int id)
    {
        var genre = await genreRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(Genre));

        var genreDto = mapper.Map<GetGenreDto>(genre);

        return genreDto;
    }

    public async Task AddItemAsync(SetGenreDto genreDto)
    {
        var genre = mapper.Map<Genre>(genreDto);

        await genreRepo.AddAsync(genre);
    }

    public async Task UpdateItemByIdAsync(int id, SetGenreDto genreDto)
    {
        var genre = await genreRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(Genre));

        mapper.Map(genreDto, genre);

        await genreRepo.UpdateAsync(genre);
    }

    public async Task DeleteItemByIdAsync(int id)
    {
        var genre = await genreRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(Genre));

        await genreRepo.DeleteAsync(genre);
    }
}