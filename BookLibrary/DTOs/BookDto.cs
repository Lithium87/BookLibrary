public class BookDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Pages { get; set; }
    public string Isbn { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
}