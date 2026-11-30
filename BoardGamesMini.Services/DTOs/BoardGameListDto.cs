namespace BoardGamesMini.Services.DTOs;

public class BoardGameListDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public int MinPlayers { get; set; }
    public int MaxPlayers { get; set; }
    public string PublisherName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
