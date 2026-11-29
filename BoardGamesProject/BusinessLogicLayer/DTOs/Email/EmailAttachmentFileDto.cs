namespace BusinessLogicLayer.DTOs.Email;

public class EmailAttachmentFileDto
{
    public bool IsInline { get; set; } = false;

    public required string Filename { get; set; }

    public required Stream Data { get; set; }

    public required string ContentType { get; set; }

    public string ContentId { get; set; }
}