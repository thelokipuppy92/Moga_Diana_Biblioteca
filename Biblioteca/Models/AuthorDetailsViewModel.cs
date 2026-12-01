namespace Biblioteca.Models;

public record AuthorBookRow(string Title, string Genre, decimal Price, int Orders);

public class AuthorDetailsViewModel
{
    public Author Author { get; set; } = null!;
    public List<AuthorBookRow> Books { get; set; } = [];
    public int TotalOrders { get; set; }
    public decimal AveragePrice { get; set; }   // [V4] B1 — calculat în SQL
}
