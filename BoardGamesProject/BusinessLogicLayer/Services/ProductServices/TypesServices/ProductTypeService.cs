using AutoMapper;
using BusinessLogicLayer.DTOs.ProductType;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces.IProductServices.ITypesServices;
using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using DataAccessLayer.Helpers;
using DataAccessLayer.Interfaces;

namespace BusinessLogicLayer.Services.ProductServices.TypesServices;

public class ProductTypeService(IUnitOfWork<DataContext> unitOfWork, IMapper mapper) : IProductTypeService
{
    private readonly IRepository<ProductType> productTypeRepo = unitOfWork.GetRepository<ProductType>(false);

    public async Task<PagedList<GetProductTypeDto>> GetPaginatedItemsAsync(PaginationParams paginationParams)
    {
        var productTypes = await productTypeRepo.GetPaginatedDataAsync(paginationParams);

        var productTypeDtos = mapper.Map<PagedList<GetProductTypeDto>>(productTypes);

        return productTypeDtos;
    }

    public async Task<GetProductTypeDto> GetItemByIdAsync(int id)
    {
        var productType = await productTypeRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(ProductType));

        var productTypeDto = mapper.Map<GetProductTypeDto>(productType);

        return productTypeDto;
    }

    public async Task AddItemAsync(SetProductTypeDto productTypeDto)
    {
        var productType = mapper.Map<ProductType>(productTypeDto);

        await productTypeRepo.AddAsync(productType);
    }

    public async Task UpdateItemByIdAsync(int id, SetProductTypeDto productTypeDto)
    {
        var productType = await productTypeRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(ProductType));

        mapper.Map(productTypeDto, productType);

        await productTypeRepo.UpdateAsync(productType);
    }

    public async Task DeleteItemByIdAsync(int id)
    {
        var productType = await productTypeRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(ProductType));

        await productTypeRepo.DeleteAsync(productType);
    }
}