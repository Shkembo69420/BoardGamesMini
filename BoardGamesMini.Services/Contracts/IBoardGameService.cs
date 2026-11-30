using BoardGamesMini.Services.DTOs;

namespace BoardGamesMini.Services.Contracts;

public interface IBoardGameService
{
    List<BoardGameListDto> GetAll();
}
