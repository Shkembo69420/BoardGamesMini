using AutoMapper;
using BoardGamesMini.Services.DTOs;
using SchollLibraryMini.Web.Models.BoardGames;

namespace SchollLibraryMini.Web.Mappings;

public class BoardGameMappingProfile : Profile
{
    public BoardGameMappingProfile()
    {
        CreateMap<BoardGameCreateViewModel, BoardGameCreateDto>();
    }
}
