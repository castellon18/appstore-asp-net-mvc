using AppStore.Repositories.Interfaces;

namespace AppStore.Repositories
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _environment;

        public FileService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public bool DeleteImage(string imageFileName)
        {
            try
            {
                string wwwPath = _environment.WebRootPath;
                string path = Path.Combine(wwwPath, $"assets\\{imageFileName}");
                bool fileExists = File.Exists(path);
                if (fileExists)
                {
                    File.Delete(path);
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public Tuple<int, string> SaveImage(IFormFile formFile)
        {
            try
            {
                string wwwPath = _environment.WebRootPath;
                string path = Path.Combine(wwwPath, "assets/upload");
                if (Directory.Exists(path) is false)
                {
                    Directory.CreateDirectory(path);
                }
                string fileExtension = Path.GetExtension(formFile.FileName);
                string[] allowedExtensions = [".jpg", ".png", ".jpeg"];
                bool containExtension = allowedExtensions.Contains(fileExtension);
                if (containExtension is false)
                {
                    return new Tuple<int, string>(0, $"Solo estan permitidas las extensiones: {allowedExtensions}");
                }
                string uniqueString = Guid.NewGuid().ToString();
                string newFileName = uniqueString + fileExtension;
                string fileWithPath = Path.Combine(path, newFileName);
                using Stream stream = new FileStream(fileWithPath, FileMode.Create);
                formFile.CopyTo(stream);
                stream.Close();
                return new Tuple<int, string>(1, $"{newFileName}");
            }
            catch (Exception ex)
            {
                return new Tuple<int, string>(0, $"Error al guardar la imagen. Detalle: {ex.Message}");
            }
        }
    }
}