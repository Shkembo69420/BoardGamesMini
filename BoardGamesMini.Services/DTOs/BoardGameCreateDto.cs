namespace BoardGamesMini.Services.DTOs;

public class BoardGameCreateDto
{
    public string Name { get; set; } = string.Empty;
    public int MinPlayers { get; set; }
    public int MaxPlayers { get; set; }
    public string Description { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public int PublisherId { get; set; }
}
