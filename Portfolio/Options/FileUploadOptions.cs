namespace Portfolio.Options
{
    public class FileUploadOptions
    {
        public string ImageFolder { get; set; } = string.Empty;
        public int MaxFileSizeMB { get; set; }
        public string[] AllowedExtensions { get; set; } =Array.Empty<string>();
    }
}
