using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VideoGameApi.Data;

namespace VideoGameApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideoGameController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public VideoGameController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<VideoGame>>> GetVideoGames()
        {
            var videoGames = await _context.VideoGames.ToListAsync();

            return Ok(videoGames);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<VideoGame>> GetVideoGameById(int id)
        {
            var videoGame = await _context.VideoGames.FindAsync(id);

            if (videoGame == null)
            {
                return NotFound();
            }

            return Ok(videoGame);
        }

        [HttpPost]
        public async Task<ActionResult<VideoGame>> CreateVideoGame(VideoGame videoGame)
        {
            if (videoGame == null)
            {
                return BadRequest("Video game data is null.");
            }
            _context.VideoGames.Add(videoGame);

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetVideoGameById), new { id = videoGame.Id }, videoGame);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateVideoGame(int id, VideoGame videoGame)
        {
            var existingVideoGame = await _context.VideoGames.FindAsync(id);

            if (existingVideoGame == null)
            {
                return NotFound();
            }

            if (videoGame == null)
            {
                return BadRequest("Video game data is null.");
            }

            existingVideoGame.Title = videoGame.Title;
            existingVideoGame.Platform = videoGame.Platform;
            existingVideoGame.Developer = videoGame.Developer;
            existingVideoGame.Publisher = videoGame.Publisher;

            _context.VideoGames.Update(existingVideoGame);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVideoGame(int id)
        {
            var videoGame = await _context.VideoGames.FindAsync(id);
            if (videoGame == null)
            {
                return NotFound();
            }
            _context.VideoGames.Remove(videoGame);
            await _context.SaveChangesAsync();
            return NoContent();
        }

    }
}
