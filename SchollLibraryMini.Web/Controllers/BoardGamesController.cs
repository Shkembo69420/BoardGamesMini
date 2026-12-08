using AutoMapper;
using BoardGamesMini.Services.Contracts;
using BoardGamesMini.Services.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SchollLibraryMini.Web.Models.BoardGames;

namespace SchollLibraryMini.Web.Controllers;

public class BoardGamesController : Controller
{
    private readonly IBoardGameService _boardGameService;
    private readonly IMapper _mapper;

    public BoardGamesController(IBoardGameService boardGameService, IMapper mapper)
    {
        _boardGameService = boardGameService;
        _mapper = mapper;
    }

    public IActionResult Index()
    {
        var viewModel = new BoardGamesIndexViewModel
        {
            BoardGames = _boardGameService.GetAll()
        };

        return View(viewModel);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var model = new BoardGameCreateViewModel();
        PopulateOptions(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(BoardGameCreateViewModel model)
    {
        if (ModelState.IsValid && _boardGameService.NameExists(model.Name))
        {
            ModelState.AddModelError(nameof(model.Name), "Вече съществува настолна игра с това име.");
        }

        if (!ModelState.IsValid)
        {
            PopulateOptions(model);
            return View(model);
        }

        var dto = _mapper.Map<BoardGameCreateDto>(model);
        _boardGameService.Create(dto);

        return RedirectToAction(nameof(Index));
    }

    private void PopulateOptions(BoardGameCreateViewModel model)
    {
        model.Categories = _boardGameService.GetCategories()
            .Select(category => new SelectListItem(category.Name, category.Id.ToString()));

        model.Publishers = _boardGameService.GetPublishers()
            .Select(publisher => new SelectListItem(publisher.Name, publisher.Id.ToString()));
    }
}
