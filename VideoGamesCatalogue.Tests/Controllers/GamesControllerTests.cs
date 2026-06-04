using Microsoft.EntityFrameworkCore;
using VideoGamesCatalogue_CoreWebApi.Controllers;
using VideoGamesCatalogue_CoreWebApi.Data;
using VideoGamesCatalogue_CoreWebApi.Models;

using System.Threading.Tasks;
using System.Collections.Generic;
using Xunit;
using System;

namespace VideoGamesCatalogue.Tests.Controllers
{
    public class GamesControllerTests
    {
        private AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                //.UseInMemoryDatabase("TestDb")
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // Use unique DB for each test
                .Options;
            return new AppDbContext(options);
        }

        [Fact]
        public async Task GetGames_ReturnsAllGames()
        {
            var context = GetDbContext();

            context.Platforms.Add(new Platforms { PlatformId = 1, PlatformName = "Test Platform" });
            context.Genres.Add(new Genres { GenreId = 1, GenreName = "Test Genre" });
            context.SaveChanges();

            context.Games.Add(new Games
            {
                Title = "Test Game",
                Developer = "Test Developer",
                Publisher = "Test Publisher",
                ReleaseDate = System.DateTime.Today,
                Description = "Test Description",
                PlatformId = 1,
                GenreId = 1
            });
            context.SaveChanges();
            var controller = new GameController(context);
            var result = await controller.GetGames();
            var ok = Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(result.Result);
            var games = Assert.IsType<List<Games>>(ok.Value);
            Assert.Single(games);
            Assert.Equal("Test Game", games[0].Title);
        }

        [Fact]
        public async Task GetGame_ReturnsNotFound_WhenGameDoesNotExist()
        {
            var context = GetDbContext();
            var controller = new GameController(context);

            var result = await controller.GetGame(999);

            Assert.IsType<Microsoft.AspNetCore.Mvc.NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task CreateGame_AddsGameToDatabase()
        {
            var context = GetDbContext();
            var controller = new GameController(context);

            var newGame = new Games
            {
                Title = "New Game",
                Developer = "Dev",
                Publisher = "Pub",
                ReleaseDate = DateTime.Today,
                Description = "Desc",
                PlatformId = 1,
                GenreId = 1
            };

            var result = await controller.CreateGame(newGame);

            var createdGame = context.Games.FirstOrDefault(g => g.Title == "New Game");
            Assert.NotNull(createdGame);
            Assert.Equal("Dev", createdGame.Developer);
        }

        [Fact]
        public async Task UpdateGame_UpdatesExistingGame()
        {
            var context = GetDbContext();
            var game = new Games
            {
                Title = "Old Title",
                Developer = "Dev",
                Publisher = "Pub",
                ReleaseDate = DateTime.Today,
                Description = "Desc",
                PlatformId = 1,
                GenreId = 1
            };
            context.Games.Add(game);
            context.SaveChanges();

            var controller = new GameController(context);

            game.Title = "Updated Title";
            var result = await controller.UpdateGame(game.GameId, game);

            var updatedGame = context.Games.Find(game.GameId);
            Assert.Equal("Updated Title", updatedGame.Title);
            Assert.IsType<Microsoft.AspNetCore.Mvc.NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteGame_RemovesGameFromDatabase()
        {
            var context = GetDbContext();
            var game = new Games
            {
                Title = "To Delete",
                Developer = "Dev",
                Publisher = "Pub",
                ReleaseDate = DateTime.Today,
                Description = "Desc",
                PlatformId = 1,
                GenreId = 1
            };
            context.Games.Add(game);
            context.SaveChanges();

            var controller = new GameController(context);

            var result = await controller.DeleteGame(game.GameId);

            Assert.IsType<Microsoft.AspNetCore.Mvc.NoContentResult>(result);
            Assert.Null(context.Games.Find(game.GameId));
        }

        [Fact]
        public async Task GetPlatforms_ReturnsAllPlatforms()
        {
            var context = GetDbContext();
            context.Platforms.Add(new Platforms { PlatformId = 1, PlatformName = "PC" });
            context.Platforms.Add(new Platforms { PlatformId = 2, PlatformName = "PlayStation 5" });
            context.SaveChanges();

            var controller = new GameController(context);
            var result = await controller.GetPlatforms();

            var ok = Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(result.Result);
            var platforms = Assert.IsType<List<Platforms>>(ok.Value);
            Assert.Equal(2, platforms.Count);
        }

        [Fact]
        public async Task GetGenres_ReturnsAllGenres()
        {
            var context = GetDbContext();
            context.Genres.Add(new Genres { GenreId = 1, GenreName = "Action" });
            context.Genres.Add(new Genres { GenreId = 2, GenreName = "RPG" });
            context.SaveChanges();

            var controller = new GameController(context);
            var result = await controller.GetGenres();

            var ok = Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(result.Result);
            var genres = Assert.IsType<List<Genres>>(ok.Value);
            Assert.Equal(2, genres.Count);
        }

        [Fact]
        public async Task UpdateGame_ReturnsBadRequest_WhenIdsMismatch()
        {
            var context = GetDbContext();
            var controller = new GameController(context);

            var game = new Games
            {
                GameId = 1,
                Title = "Game",
                Developer = "Dev",
                Publisher = "Pub",
                ReleaseDate = DateTime.Today,
                Description = "Desc",
                PlatformId = 1,
                GenreId = 1
            };

            var result = await controller.UpdateGame(99, game);

            Assert.IsType<Microsoft.AspNetCore.Mvc.BadRequestResult>(result);
        }

        [Fact]
        public async Task UpdateGame_ReturnsNotFound_WhenGameDoesNotExist()
        {
            var context = GetDbContext();
            var controller = new GameController(context);

            var game = new Games
            {
                GameId = 999,
                Title = "Ghost Game",
                Developer = "Dev",
                Publisher = "Pub",
                ReleaseDate = DateTime.Today,
                Description = "Desc",
                PlatformId = 1,
                GenreId = 1
            };

            var result = await controller.UpdateGame(999, game);

            Assert.IsType<Microsoft.AspNetCore.Mvc.NotFoundResult>(result);
        }

        [Fact]
        public async Task DeleteGame_ReturnsNotFound_WhenGameDoesNotExist()
        {
            var context = GetDbContext();
            var controller = new GameController(context);

            var result = await controller.DeleteGame(999);

            Assert.IsType<Microsoft.AspNetCore.Mvc.NotFoundResult>(result);
        }

        [Fact]
        public async Task CreateGame_ReturnsCreatedAtAction()
        {
            var context = GetDbContext();
            var controller = new GameController(context);

            var newGame = new Games
            {
                Title = "Created Game",
                Developer = "Dev",
                Publisher = "Pub",
                ReleaseDate = DateTime.Today,
                Description = "Desc",
                PlatformId = 1,
                GenreId = 1
            };

            var result = await controller.CreateGame(newGame);

            var createdResult = Assert.IsType<Microsoft.AspNetCore.Mvc.CreatedAtActionResult>(result.Result);
            var createdGame = Assert.IsType<Games>(createdResult.Value);
            Assert.Equal("Created Game", createdGame.Title);
        }
    }
}
