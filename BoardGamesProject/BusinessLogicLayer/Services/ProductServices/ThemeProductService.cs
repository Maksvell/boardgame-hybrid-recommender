using AutoMapper;
using BusinessLogicLayer.DTOs.Theme;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces.IProductServices;
using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using DataAccessLayer.Interfaces;

namespace BusinessLogicLayer.Services.ProductServices;

public class ThemeProductService(IUnitOfWork<DataContext> unitOfWork, IMapper mapper) : IThemeProductService
{
    private readonly IRepository<ThemeProduct> themeProductRepo = unitOfWork.GetRepository<ThemeProduct>(false);

    public async Task<ThemeProductDto> GetItemByIdAsync(int id)
    {
        var themeProduct = await themeProductRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(ThemeProduct));

        var themeProductDto = mapper.Map<ThemeProductDto>(themeProduct);

        return themeProductDto;
    }

    public async Task AddItemAsync(ThemeProductDto themeProductDto)
    {
        var themeProduct = mapper.Map<ThemeProduct>(themeProductDto);

        await themeProductRepo.AddAsync(themeProduct);
    }

    public async Task AddRangeAsync(List<ThemeProductDto> themeProductDtos)
    {
        var themeProducts = mapper.Map<List<ThemeProduct>>(themeProductDtos);

        await themeProductRepo.AddRangeAsync(themeProducts);
    }

    public async Task DeleteItemAsync(ThemeProductDto tpDto)
    {
        var themeProduct = await themeProductRepo.FirstOrDefaultAsync(x => x.ProductId == tpDto.ProductId
            && x.ThemeId == tpDto.ThemeId) ?? throw new ObjectNotFoundException(typeof(ThemeProduct));

        await themeProductRepo.DeleteAsync(themeProduct);
    }

    public async Task DeleteItemByIdAsync(int id)
    {
        var themeProduct = await themeProductRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(ThemeProduct));

        await themeProductRepo.DeleteAsync(themeProduct);
    }
}
