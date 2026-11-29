using BusinessLogicLayer.DTOs.GameFile;
using DataAccessLayer.Entities;

namespace BusinessLogicLayer.Interfaces.IProductServices.IGameInfoServices;

public interface IGameFilesService
{
    Task AddFileAsync(int gameInfoId, SetGameFileDto gameFileDto);
    Task DeleteFileAsync(int gameFileId);
    Task DeleteRangeFilesAsync(List<GameFiles> gameFiles);
}