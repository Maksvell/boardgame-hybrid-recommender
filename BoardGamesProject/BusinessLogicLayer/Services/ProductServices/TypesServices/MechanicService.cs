using AutoMapper;
using BusinessLogicLayer.DTOs.Mechanic;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Interfaces.IProductServices.ITypesServices;
using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using DataAccessLayer.Helpers;
using DataAccessLayer.Interfaces;

namespace BusinessLogicLayer.Services.ProductServices.TypesServices;

public class MechanicService(IUnitOfWork<DataContext> unitOfWork, IMapper mapper) : IMechanicService
{
    private readonly IRepository<Mechanic> mechanicRepo = unitOfWork.GetRepository<Mechanic>(false);

    public async Task<PagedList<GetMechanicDto>> GetPaginatedItemsAsync(PaginationParams paginationParams)
    {
        var mechanics = await mechanicRepo.GetPaginatedDataAsync(paginationParams);

        return mapper.Map<PagedList<GetMechanicDto>>(mechanics);
    }

    public async Task<GetMechanicDto> GetItemByIdAsync(int id)
    {
        var mechanic = await mechanicRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(Mechanic));

        return mapper.Map<GetMechanicDto>(mechanic);
    }

    public async Task AddItemAsync(SetMechanicDto mechanicDto)
    {
        var mechanic = mapper.Map<Mechanic>(mechanicDto);

        await mechanicRepo.AddAsync(mechanic);
    }

    public async Task UpdateItemByIdAsync(int id, SetMechanicDto mechanicDto)
    {
        var mechanic = await mechanicRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(Mechanic));

        mapper.Map(mechanicDto, mechanic);

        await mechanicRepo.UpdateAsync(mechanic);
    }

    public async Task DeleteItemByIdAsync(int id)
    {
        var mechanic = await mechanicRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(Mechanic));

        await mechanicRepo.DeleteAsync(mechanic);
    }
}
