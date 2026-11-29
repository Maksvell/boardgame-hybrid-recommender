namespace DataAccessLayer.Interfaces;

public interface IWithPhotoRepository<TEntityPhoto> where TEntityPhoto : class
{
    Task<IEnumerable<TEntityPhoto>?> GetAllPhotosForEntityAsync(int entityId);
    Task AddRangePhotosAsync(IEnumerable<TEntityPhoto> photos);
    Task DeleteRangePhotosAsync(IEnumerable<TEntityPhoto> photos);
    Task<TEntityPhoto?> GetPhotoForEntityByIdAsync(int entityId, int photoId);
    Task<bool> EntityHasPhotosAsync(int id);
}