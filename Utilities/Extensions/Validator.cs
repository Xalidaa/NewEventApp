using NewEventApp.Utilities.Enums;

namespace NewEventApp.Utilities.Extensions
{
    public static class Validator
    {
        public static bool ValidateType(this IFormFile formFile,string type)
        {
            if (formFile.ContentType.Contains(type))
            {
                return true;
            }
            return false;
        }

        public static bool ValidateSize(this IFormFile formFile,FileSize fileSize,int size)
        {
            switch (fileSize)
            {
                case FileSize.KB:
                    return formFile.Length > size * 1024;
                case FileSize.MB:
                    return formFile.Length > size * 1024 * 1024;
                case FileSize.GB:
                    return formFile.Length > size * 1024 * 1024 * 1024;
            }
            return false;
        }

        public static async Task<string> CreateFile(this IFormFile formFile,params string[] roots)
        {
            string filename = String.Concat(Guid.NewGuid().ToString(), formFile.FileName);
            string path = String.Empty;
            for(int i = 0; i < roots.Length; i++)
            {
                path = Path.Combine(path, roots[i]);
            }
            path = Path.Combine(path, filename);


            using (FileStream fileStream = new FileStream(path, FileMode.Create))
            {
                await formFile.CopyToAsync(fileStream);
            }

                return filename;
        }

        public static async void DeleteFile(this string filename,params string[] roots)
        {
            string path = String.Empty;
            for(int i = 0; i < roots.Length; i++)
            {
                path = Path.Combine(path, roots[i]);
            }
            path = Path.Combine(path, filename);
            File.Delete(path);
        }
    }
}
