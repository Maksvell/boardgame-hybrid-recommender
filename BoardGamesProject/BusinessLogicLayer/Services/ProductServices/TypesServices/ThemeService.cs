using AutoMapper;
using BusinessLogicLayer.DTOs.Theme;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces.IProductServices.ITypesServices;
using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using DataAccessLayer.Helpers;
using DataAccessLayer.Interfaces;

namespace BusinessLogicLayer.Services.ProductServices.TypesServices;

public class ThemeService(IUnitOfWork<DataContext> unitOfWork, IMapper mapper) : IThemeService
{
    private readonly IRepository<Theme> themeRepo = unitOfWork.GetRepository<Theme>(false);

    public async Task<PagedList<GetThemeDto>> GetPaginatedItemsAsync(PaginationParams paginationParams)
    {
        var themes = await themeRepo.GetPaginatedDataAsync(paginationParams);

        var themeDtos = mapper.Map<PagedList<GetThemeDto>>(themes);

        return themeDtos;
    }

    public async Task<GetThemeDto> GetItemByIdAsync(int id)
    {
        var theme = await themeRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(Theme));

        var themeDto = mapper.Map<GetThemeDto>(theme);

        return themeDto;
    }

    public async Task AddItemAsync(SetThemeDto dto)
    {
        var theme = mapper.Map<Theme>(dto);

        await themeRepo.AddAsync(theme);
    }

    public async Task UpdateItemByIdAsync(int id, SetThemeDto dto)
    {
        var theme = await themeRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(Theme));

        mapper.Map(dto, theme);

        await themeRepo.UpdateAsync(theme);
    }

    public async Task DeleteItemByIdAsync(int id)
    {
        var theme = await themeRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(Theme));

        await themeRepo.DeleteAsync(theme);
    }
}