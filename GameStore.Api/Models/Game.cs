namespace GameStore.Api.Models;

public class Game
{
    public int Id { get; set; }
    
    public required string Name { get; set; }

    public Genre? Genre { get; set; } // composite property (navigation property)

    public int GenreId { get; set; }

    public decimal Price { get; set; }  

    public DateOnly ReleasedDate { get; set; }
}
