namespace MemoryCloudRetro.Models
{
    public class GameSave
    {
        public int Id { get; set; }

        public string GameTitle { get; set; } = string.Empty;

        public string Console { get; set; } = string.Empty;

        public string? Region { get; set; }

        public string? Description { get; set; }

        public string OriginalFileName { get; set; } = string.Empty;

        public string StoredFileName { get; set; } = string.Empty;

        public string StoragePath { get; set; } = string.Empty;

        public string FileExtension { get; set; } = string.Empty;

        public long FileSizeBytes { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public int UserId { get; set; }

        public User User { get; set; } = null!;
    }
}