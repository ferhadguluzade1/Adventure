namespace Adventure.Utilities.FileUpload
{
    public static class FileUpload
    {
        public static async Task<string> SaveImage(this IFormFile file, IWebHostEnvironment env, string path)
        {

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            string fileName = Guid.NewGuid() + "_" + file.FileName;
            string fullPath = Path.Combine(env.WebRootPath, path, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return fileName;
        }
    }
}
