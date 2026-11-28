namespace GiveAID.Models;

public class GalleryImage
{
    public int Id { get; set; }
    public string Caption { get; set; } = "";
    public string Category { get; set; } = "";
    public string ImagePath { get; set; } = "";
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
}
