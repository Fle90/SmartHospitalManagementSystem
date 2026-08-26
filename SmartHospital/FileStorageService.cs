using SmartHospitalSystem.Core.Interfaces;

namespace SmartHospital
{
    public class LocalFileStorageService : IFileStorageService
    {
        private readonly IWebHostEnvironment env;

        public LocalFileStorageService(IWebHostEnvironment env)
        {
            this.env = env;
        }
        public async Task<string> SaveAsync(IFormFile file)
        {
            var folder = Path.Combine(env.WebRootPath,"test-results");
            if (!Directory.Exists(folder)) 
            {
                Directory.CreateDirectory(folder);
            }
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var path = Path.Combine(folder, fileName);
            using var stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);
            return $"/test-results/{fileName}";
        }
    }
}
