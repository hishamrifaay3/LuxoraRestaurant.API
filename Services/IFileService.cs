namespace LuxoraRestaurant.API.Services
{
    public interface IFileService
    {
        Task<string> UploadImageAsync(IFormFile file, string folderName);
        void DeleteImage(string imagePath); // عشان لو حبيت تمسح صنف تمسح صورته
    }
}
