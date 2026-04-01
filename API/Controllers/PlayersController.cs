using Microsoft.AspNetCore.Mvc;
using Core.Entities;
using Infrastrucuture.Data;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Eventing.Reader;
namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlayersController:ControllerBase
{
    private readonly StoreContext context;
    public PlayersController(StoreContext context)
    {
        this.context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Player>>> GetPlayers()
    {
        return await context.Players.ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Player>> GetPlayer(int id)
    {
        var player = await context.Players.FindAsync(id);

        if(player == null) return NotFound();
        return player; 
    }

    [HttpPost]
    public async Task<ActionResult<Player>> CreatePlayer(Player player)
    {
        context.Players.Add(player);
        await context.SaveChangesAsync();

        return player;
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> UpdatePlayer(int id, Player player)
    {
        if(player.Id != id || !PlayerExists(id)) return BadRequest("Cannot update player");
        context.Entry(player).State = EntityState.Modified;
        await context.SaveChangesAsync();
        return NoContent();

    }

    private bool PlayerExists(int id)
    {
        return context.Players.Any(p => p.Id == id);
    }

}