using AutoMapper;
using BusinessLogicLayer.DTOs.Category;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces.IProductServices.ITypesServices;
using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using DataAccessLayer.Helpers;
using DataAccessLayer.Interfaces;

namespace BusinessLogicLayer.Services.ProductServices.TypesServices;

public class CategoryServices(IUnitOfWork<DataContext> unitOfWork, IMapper mapper) : ICategoryService
{
    private readonly IRepository<Category> categoryRepo = unitOfWork.GetRepository<Category>(false);

    public async Task<PagedList<GetCategoryDto>> GetPaginatedItemsAsync(PaginationParams paginationParams)
    {
        var categorys = await categoryRepo.GetPaginatedDataAsync(paginationParams);

        var categoryDtos = mapper.Map<PagedList<GetCategoryDto>>(categorys);

        return categoryDtos;
    }

    public async Task<GetCategoryDto> GetItemByIdAsync(int id)
    {
        var category = await categoryRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(Category));

        var categoryDto = mapper.Map<GetCategoryDto>(category);

        return categoryDto;
    }

    public async Task AddItemAsync(SetCategoryDto categoryDto)
    {
        var category = mapper.Map<Category>(categoryDto);

        await categoryRepo.AddAsync(category);
    }

    public async Task UpdateItemByIdAsync(int id, SetCategoryDto categoryDto)
    {
        var category = await categoryRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(Category));

        mapper.Map(categoryDto, category);

        await categoryRepo.UpdateAsync(category);
    }

    public async Task DeleteItemByIdAsync(int id)
    {
        var category = await categoryRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(Category));

        await categoryRepo.DeleteAsync(category);
    }
}