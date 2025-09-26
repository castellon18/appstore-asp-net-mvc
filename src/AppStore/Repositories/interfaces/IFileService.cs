namespace AppStore.Repositories.Interfaces
{
    public interface IFileService
    {
        bool DeleteImage(string imageFileName);
        Tuple<int, string> SaveImage(IFormFile formFile);
    }
}