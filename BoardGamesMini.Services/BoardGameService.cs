using BoardGamesMini.Data;
using BoardGamesMini.Data.Entities;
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

    public List<BoardGameOptionDto> GetCategories()
    {
        return _context.Categories
            .OrderBy(category => category.Name)
            .Select(category => new BoardGameOptionDto { Id = category.Id, Name = category.Name })
            .ToList();
    }

    public List<BoardGameOptionDto> GetPublishers()
    {
        return _context.Publishers
            .OrderBy(publisher => publisher.Name)
            .Select(publisher => new BoardGameOptionDto { Id = publisher.Id, Name = publisher.Name })
            .ToList();
    }

    public bool NameExists(string name)
    {
        var normalizedName = name.Trim().ToLower();
        return _context.BoardGames.Any(game => game.Name.ToLower() == normalizedName);
    }

    public void Create(BoardGameCreateDto dto)
    {
        var boardGame = new BoardGame
        {
            Name = dto.Name.Trim(),
            MinPlayers = dto.MinPlayers,
            MaxPlayers = dto.MaxPlayers,
            Description = dto.Description.Trim(),
            CategoryId = dto.CategoryId,
            PublisherId = dto.PublisherId
        };

        _context.BoardGames.Add(boardGame);
        _context.SaveChanges();
    }
}
