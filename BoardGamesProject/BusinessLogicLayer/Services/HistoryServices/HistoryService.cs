using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using DataAccessLayer.Helpers;
using AutoMapper;
using DataAccessLayer.Interfaces;
using BusinessLogicLayer.DTOs.History;
using BusinessLogicLayer.Interfaces.IHistoryServices;
using BusinessLogicLayer.Exceptions;

namespace BusinessLogicLayer.Services.HistoryServices;

public class HistoryService(IUnitOfWork<DataContext> unitOfWork, IMapper mapper) : IHistoryService
{
    private readonly IRepository<History> historyRepo = unitOfWork.GetRepository<History>(false);

    public async Task<PagedList<GetHistoryDto>> GetPaginatedItemsAsync(PaginationParams paginationParams)
    {
        var history = await historyRepo.GetPaginatedDataAsync(paginationParams);

        var historyDtos = mapper.Map<PagedList<GetHistoryDto>>(history);

        return historyDtos;
    }

    public async Task<GetHistoryDto> GetItemByIdAsync(int id)
    {
        var history = await historyRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(History));

        var historyDto = mapper.Map<GetHistoryDto>(history);

        return historyDto;
    }

    public async Task AddItemAsync(SetHistoryDto historyDto)
    {
        var history = mapper.Map<History>(historyDto);

        history.Date = DateTime.UtcNow;

        await historyRepo.AddAsync(history);
    }

    public async Task AddRangeAsync(List<SetHistoryDto> historyDto)
    {
        var histories = mapper.Map<List<History>>(historyDto);

        foreach (var history in histories)
        {
            history.Date = DateTime.UtcNow;
        }

        await historyRepo.AddRangeAsync(histories);
    }

    public async Task DeleteItemByIdAsync(int id)
    {
        var history = await historyRepo.GetByIdAsync(id) ?? throw new ObjectNotFoundException(typeof(History));

        await historyRepo.DeleteAsync(history);
    }

    public async Task DeleteRangeForProductAsync(int productId)
    {
        var histories = historyRepo.FindEnumerable(x => x.ProductId == productId);

        await historyRepo.DeleteRangeAsync(histories);
    }
}
