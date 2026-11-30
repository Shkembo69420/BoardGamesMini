using BoardGamesMini.Services.DTOs;

namespace SchollLibraryMini.Web.Models.BoardGames;

public class BoardGamesIndexViewModel
{
    public IReadOnlyList<BoardGameListDto> BoardGames { get; set; } = Array.Empty<BoardGameListDto>();
}
