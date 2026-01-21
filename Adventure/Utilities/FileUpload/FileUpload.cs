namespace Adventure.Utilities.FileUpload
{
    public static class FileUpload
    {
        public static async Task<string> SaveImage(this IFormFile file, IWebHostEnvironment env, string path)
        {
            string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            string fullPath = Path.Combine(env.WebRootPath, path);

            if (!Directory.Exists(fullPath))
            {
                Directory.CreateDirectory(fullPath);
            }

            using FileStream stream = new(Path.Combine(fullPath, fileName), FileMode.Create);

            await file.CopyToAsync(stream);
            return fileName;
        }
    }
}
