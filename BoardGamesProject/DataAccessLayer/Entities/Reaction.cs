namespace DataAccessLayer.Entities;

public class Reaction
{
    public int Id { get; set; }
    public int ReviewId { get; set; }
    public int UserId { get; set; }
    public bool IsPositive { get; set; }
}