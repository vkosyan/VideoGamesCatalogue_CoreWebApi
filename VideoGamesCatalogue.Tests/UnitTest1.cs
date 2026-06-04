using VideoGamesCatalogue_CoreWebApi.Models;
using Xunit;

namespace VideoGamesCatalogue.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void Game_CanBeCreated()
        {
            var game = new Games
            {
                GameId = 1,
                Title = "Test Game",
                Developer = "Test Developer",
                Publisher = "Test Publisher",
                ReleaseDate = DateTime.Today,
                Description = "Test Description",
                PlatformId = 1,
                GenreId = 1
            };

            Assert.Equal("Test Game", game.Title);
            Assert.Equal(1, game.PlatformId);
            Assert.Equal(1, game.GenreId);
        }
    }
}