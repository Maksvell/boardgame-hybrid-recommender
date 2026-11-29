using DataAccessLayer.Helpers;

namespace BusinessLogicLayer.DTOs.Helpers;

public class PaginationParamsDto
{
    public int PageNumber { get; set; } = 1;
    private int _pageSize = Constants.STANDART_PAGE_SIZE;
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = (value > Constants.MAX_PAGE_SIZE) ? Constants.MAX_PAGE_SIZE : value;
    }
}