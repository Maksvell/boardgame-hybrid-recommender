namespace DataAccessLayer.Helpers;

public class ReviewParams : PaginationParams
{
    public bool WithText { get; set; } = true;
    public string? OrderBy { get; set; } 
}