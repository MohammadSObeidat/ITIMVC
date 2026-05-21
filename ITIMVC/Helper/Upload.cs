namespace ITIMVC.Helper
{
    public static class Upload
    {
        public static string UploadFile(string FolderName, IFormFile File)
        {
            try
            {
                // 1) Get Directory
                string FolderPath = Directory.GetCurrentDirectory() + "/wwwroot/" + FolderName;

                // 2) Get File Name
                // Guid => Word contain from 36 character
                string extension = Path.GetExtension(File.FileName);
                string FileName = Guid.NewGuid() + extension;

                // 3) Merge Path with File Name
                string FinalPath = Path.Combine(FolderPath, FileName);

                // 4) Save File As Streams "Data Overtime"
                using (var Stream = new FileStream(FinalPath, FileMode.Create))
                {
                    File.CopyTo(Stream);
                }

                return FileName;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public static string RemoveFile(string FolderName, string fileName)
        {
            try
            {
                var directory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Files", FolderName, fileName);

                if (File.Exists(directory))
                {
                    File.Delete(directory);
                    return "File Deleted";
                }

                return "File Not Deleted";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
