using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using api.dtos;
using api.Services;

namespace Collection_Tracker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GamesController : ControllerBase
    {
        private readonly IGamesServices _services;
        public GamesController (IGamesServices services)
        {
        _services = services;
        } 

        [HttpGet]
        public async Task<ActionResult<List<GamesResponseDto>>> GetAll()
        {
            return Ok(await _services.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GamesResponseDto>> GetByID (int id)
        {
            GamesResponseDto? games = await _services.GetByIdAsync(id);
            if (games is null)
            {
                return NotFound();
            }
            return Ok(games);
        }

        [HttpPost]
        public async Task<ActionResult<GamesResponseDto>> Create ([FromBody] CreateGamesDto dto)
        {
            GamesResponseDto games = await _services.CreateAsync(dto);

            return CreatedAtAction (nameof (GetByID), new {id = games.Id}, games);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<GamesResponseDto>> Update (int id, [FromBody] UpdateGamesDto dto)
        {
            GamesResponseDto? games = await _services.UpdateAsync(id,dto);

            if(games is null)
            {
                return NotFound();
            }

            return Ok(games);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete (int id)
        {
            bool isDeleted = await _services.DeleteAsync(id);

            if (!isDeleted)
            {
                return NotFound();
            }
            return NoContent();
        }

    }
}