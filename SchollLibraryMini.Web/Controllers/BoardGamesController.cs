using BoardGamesMini.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using SchollLibraryMini.Web.Models.BoardGames;

namespace SchollLibraryMini.Web.Controllers;

public class BoardGamesController : Controller
{
    private readonly IBoardGameService _boardGameService;

    public BoardGamesController(IBoardGameService boardGameService)
    {
        _boardGameService = boardGameService;
    }

    public IActionResult Index()
    {
        var viewModel = new BoardGamesIndexViewModel
        {
            BoardGames = _boardGameService.GetAll()
        };

        return View(viewModel);
    }

    public IActionResult Create()
    {
        return View();
    }
}
