using BusinessLogicLayer.DTOs.Genre;
using BusinessLogicLayer.Interfaces.IGenericServices;

namespace BusinessLogicLayer.Interfaces.IProductServices.ITypesServices;

public interface IGenreService : IBaseService<GetGenreDto, SetGenreDto>,
    IPaginationService<GetGenreDto>,
    IUpdateService<SetGenreDto>
{ }