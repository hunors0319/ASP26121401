using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASP26121401.Models;
using ASP26121401.Data;

namespace ASP26121401.Controllers;

[Route("api/[controller]")]
[ApiController]


public class BoardGamesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public BoardGamesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/BoardGames
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BoardGame>>> GetBoardGames()
    {
        return await _context.BoardGames.OrderBy(x => x.Title).ToListAsync();
    }

    // GET: api/boardgames/players/7
    [HttpGet("players/{count:int}")]
    public async Task<ActionResult<IEnumerable<BoardGame>>> GetBoardGamesByPlayerAmount(int count)
    {
        return await _context.BoardGames
            .Where(x => x.IsAvailable == true && x.MinPlayers <= count && x.MaxPlayers >= count)
            .OrderBy(x => x.PlayingTime)
            .ThenBy(x => x.Title)
            .ToListAsync();
    }

    // GET: api/BoardGame/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BoardGame>> GetBoardGame(int id)
    {
        var boardgame = await _context.BoardGames.FindAsync(id);

        if (boardgame == null)
        {
            return NotFound();
        }

        return boardgame;
    }

    // POST: api/BoardGame
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<BoardGame>> PostBoardGame(CreateBoardGameDTO dto)
    {
        var boardgame = new BoardGame
        {
            Title = dto.Title,
            Publisher = dto.Publisher,
            MinPlayers = dto.MinPlayers,
            MaxPlayers = dto.MaxPlayers,
            PlayingTime = dto.PlayingTime,
            MinAge = dto.MinAge,
            IsAvailable = true,
        };
        _context.BoardGames.Add(boardgame);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetBoardGame), new { id = boardgame.Id }, boardgame);
    }

    // PUT: api/BoardGame/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutBoardGame(int id, UpdateBoardGameDTO dto)
    {
        var boardgame = await _context.BoardGames.FindAsync(id);
        if (boardgame is null)
        {
            return NotFound();
        }
        boardgame.Title = dto.Title;
        boardgame.Publisher = dto.Publisher;
        boardgame.MinPlayers = dto.MinPlayers;
        boardgame.MaxPlayers = dto.MaxPlayers;
        boardgame.PlayingTime = dto.PlayingTime;
        boardgame.MinAge = dto.MinAge;
        boardgame.IsAvailable = dto.IsAvailable;
        await _context.SaveChangesAsync();
        return NoContent();

    }


    // DELETE: api/BoardGame/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBoardGame(int id)
    {
        var boardgame = await _context.BoardGames.FindAsync(id);
        if (boardgame == null)
        {
            return NotFound();
        }

        _context.BoardGames.Remove(boardgame);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool BoardGameExists(int id)
    {
        return _context.BoardGames.Any(e => e.Id == id);
    }
}
