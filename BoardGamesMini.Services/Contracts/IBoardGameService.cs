using BoardGamesMini.Services.DTOs;

namespace BoardGamesMini.Services.Contracts;

public interface IBoardGameService
{
    List<BoardGameListDto> GetAll();
    List<BoardGameOptionDto> GetCategories();
    List<BoardGameOptionDto> GetPublishers();
    bool NameExists(string name);
    void Create(BoardGameCreateDto dto);
}
