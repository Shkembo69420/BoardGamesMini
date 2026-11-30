# BoardGamesMini

Учебно ASP.NET Core MVC приложение за настолни игри, изградено с Entity Framework Core и Microsoft SQL Server.

## Проекти
- `BoardGamesMini.Data` – Entity класове, `BoardGamesDbContext`, начални данни и EF Core миграции.
- `BoardGamesMini.Services` – `IBoardGameService`, `BoardGameService` и DTO класове.
- `SchollLibraryMini.Web` – MVC приложение, контролери, ViewModel-и, Razor изгледи и Dependency Injection.

## Entities и връзки
- `BoardGame` – име, минимален/максимален брой играчи, описание, `CategoryId` и `PublisherId`.
- `Category` – име, описание и колекция от настолни игри.
- `Publisher` – име, държава, уебсайт и колекция от настолни игри.

Връзките са One-to-Many: една категория има много настолни игри, както и един издател може да има много настолни игри.

## Service Layer, DTO и ViewModel
`IBoardGameService` описва операцията `GetAll()`. `BoardGameService` извлича данните от `BoardGamesDbContext` и ги проектира към `BoardGameListDto`. MVC контролерът подготвя `BoardGamesIndexViewModel`, който се използва от Razor изгледа. Web не изпраща директно Entity класове към изгледа.

## База данни и стартиране
Проектът използва SQL Server Express с подразбираща се инстанция `SQLEXPRESS`.

1. Инсталирайте SQL Server Express и SQL Server Management Studio (SSMS).
2. Ако използвате различна SQL Server инстанция, променете `ConnectionStrings:DefaultConnection` в `SchollLibraryMini.Web/appsettings.json`.
3. Отворете `SchoolLibraryMini.slnx` във Visual Studio и възстановете NuGet пакетите.
4. В Package Manager Console изпълнете:

```powershell
Update-Database -Project BoardGamesMini.Data -StartupProject SchollLibraryMini.Web -Context BoardGamesDbContext
```

5. Стартирайте `SchollLibraryMini.Web` и отворете `/BoardGames`.

Първата SQL Server миграция е `InitialSqlServerCreate`. Тя създава таблиците `Categories`, `Publishers` и `BoardGames`, заедно с първичните и външните ключове и индексите. В Development среда `DemoData` добавя примерни категории, издатели и игри.
