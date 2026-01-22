using WebApplication55.Services.Interfaces;

namespace WebApplication55.Services
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;
        public FileService(IWebHostEnvironment env)
        {
            _env = env;
            
        }
        public string GeneratePath(string folder, string fileName)
        {
           return Path.Combine(_env.WebRootPath, folder, fileName);
        }

        public string GenerateUniqueName(string fileName)
        {
           return Guid.NewGuid().ToString() + "_" + fileName;
        }

        public async Task UploadAsync(IFormFile file, string path)
        {
            using (var fileStream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }
        }
    }
}
