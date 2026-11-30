using BoardGamesMini.Data;
using BoardGamesMini.Services.Contracts;
using BoardGamesMini.Services.DTOs;

namespace BoardGamesMini.Services;

public class BoardGameService : IBoardGameService
{
    private readonly BoardGamesDbContext _context;

    public BoardGameService(BoardGamesDbContext context)
    {
        _context = context;
    }

    public List<BoardGameListDto> GetAll()
    {
        return _context.BoardGames
            .OrderBy(game => game.Name)
            .Select(game => new BoardGameListDto
            {
                Id = game.Id,
                Name = game.Name,
                CategoryName = game.Category.Name,
                MinPlayers = game.MinPlayers,
                MaxPlayers = game.MaxPlayers,
                PublisherName = game.Publisher.Name,
                Description = game.Description
            })
            .ToList();
    }
}
