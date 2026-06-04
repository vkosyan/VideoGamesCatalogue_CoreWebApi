using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VideoGamesCatalogue_CoreWebApi.Data;
using VideoGamesCatalogue_CoreWebApi.Models;

namespace VideoGamesCatalogue_CoreWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("allowCors")] 
    public class GameController(AppDbContext dbContext) : ControllerBase
    {
        private readonly AppDbContext _dbContext = dbContext;

        //[HttpGet("GetPlatforms")]
        //public List<Platforms> GetPlatforms()
        //{
        //    var resultList = _dbContext.Platforms.ToList();
        //    return resultList;
        //}
        [HttpGet("GetPlatforms")]
        public async Task<ActionResult<IEnumerable<Platforms>>> GetPlatforms()
        {
            var platformList = await _dbContext.Platforms.ToListAsync();
            return Ok(platformList);
        }

        [HttpGet("GetGenres")]
        public async Task<ActionResult<IEnumerable<Genres>>> GetGenres()
        {
            var genresList = await _dbContext.Genres.ToListAsync();
            return Ok(genresList);
        }
        
        [HttpGet]
        [HttpGet("GetGames")]
        public async Task<ActionResult<IEnumerable<Games>>> GetGames()
        {
            var gameList = await _dbContext.Games
                .Include(g => g.Platform)
                .Include(g => g.Genre)
                .ToListAsync();
            return Ok(gameList);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Games>> GetGame(int id)
        {
            var game = await _dbContext.Games
                .Include(g => g.Platform)
                .Include(g => g.Genre)
                .FirstOrDefaultAsync(g => g.GameId == id);

            if (game == null) return NotFound();
            return Ok(game);
        }

        [HttpPut("{gameId}")]
        public async Task<IActionResult> UpdateGame(int gameId, Games game)
        {
            if (gameId != game.GameId) return BadRequest();
            if (!await _dbContext.Games.AnyAsync(g => g.GameId == gameId)) return NotFound();
            _dbContext.Entry(game).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<Games>> CreateGame(Games game)
        {
            _dbContext.Games.Add(game);
            await _dbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetGame), new { id = game.GameId }, game);
        }

        [HttpDelete("{gameId}")]
        public async Task<IActionResult> DeleteGame(int gameId)
        {
            var record = await _dbContext.Games.FindAsync(gameId);
            if (record == null) return NotFound();

            _dbContext.Games.Remove(record);
            await _dbContext.SaveChangesAsync();
            return NoContent();
        }
    }
}
