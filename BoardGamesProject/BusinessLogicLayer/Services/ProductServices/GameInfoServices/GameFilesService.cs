using BusinessLogicLayer.DTOs.GameFile;
using BusinessLogicLayer.Exceptions;
using BusinessLogicLayer.Helpers;
using BusinessLogicLayer.Interfaces.IProductServices.IGameInfoServices;
using DataAccessLayer.Storage;
using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using DataAccessLayer.Interfaces;

namespace BusinessLogicLayer.Services.ProductServices.GameInfoServices;

public class GameFilesService(IUnitOfWork<DataContext> unitOfWork, IFileStorage storage) : IGameFilesService
{
    private readonly IRepository<GameFiles> filesRepo = unitOfWork.GetRepository<GameFiles>(false);

    public async Task AddFileAsync(int gameInfoId, SetGameFileDto gameFileDto)
    {
        var file = new GameFiles
        {
            GameInfoId = gameInfoId,
            Name = gameFileDto.Name,
        };

        var result = await filesRepo.AddAsync(file);

        file.Url = $"{Constants.GAME_FILES_FOLDER}/{gameInfoId}-{result.Id}";

        await filesRepo.UpdateAsync(file);

        await storage.SaveAsync(file.Url, gameFileDto.File!);
    }

    public async Task DeleteFileAsync(int gameFileId)
    {
        var file = await filesRepo.GetByIdAsync(gameFileId) ?? throw new ObjectNotFoundException(typeof(GameFiles));

        if (!string.IsNullOrEmpty(file.Url)) await storage.DeleteAsync(file.Url);

        await filesRepo.DeleteAsync(file);
    }

    public async Task DeleteRangeFilesAsync(List<GameFiles> gameFiles)
    {
        foreach (var file in gameFiles.Where(p => !string.IsNullOrEmpty(p.Url)))
        {
            await storage.DeleteAsync(file.Url!);
        }

        await filesRepo.DeleteRangeAsync(gameFiles);
    }
}