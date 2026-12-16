
using api.dtos;
using api.Repositories;
using games_api.Models;

namespace api.Services
{
    public class GamesServices : IGamesServices
    {
        private readonly IGamesRepository _repository;

        public GamesServices(IGamesRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<GamesResponseDto>> GetAllAsync()
        {
            List<Games> games = await _repository.GetAllAsync();
            return games.Select(ToDto).ToList();
        }

        public async Task<GamesResponseDto?> GetByIdAsync(int id)
        {
            Games? games = await _repository.GetByIdAsync(id);
            return games is null ? null : ToDto(games);
        }

        public async Task<GamesResponseDto> CreateAsync(CreateGamesDto request)
        {
                Games games = new Games
            {
                Name = request.Name,
                Console = request.Console,
                TimesPlayed = request.TimesPlayed,
                PlayedToday = request.PlayedToday

            };

            Games created = await _repository.AddAsync(games);
            return ToDto(created);
        }

        public async Task<GamesResponseDto?> UpdateAsync(int id, UpdateGamesDto request)
        {
            Games? games = await _repository.GetByIdAsync(id);
            if (games is null)
            {
                return null;
            }
            
            games.Name = request.Name;
            games.Console = request.Console;
            games.TimesPlayed = request.TimesPlayed;
            games.PlayedToday = request.PlayedToday;
            await _repository.UpdateAsync(games);
            return ToDto(games);
        }


        public async Task<bool> DeleteAsync(int id)
        {
            Games? games = await _repository.GetByIdAsync(id);
            if (games is null)
            {
                return false;
            }

            await _repository.DeleteAsync(games);
            return true;
        }
    
        private static GamesResponseDto ToDto(Games games)
        {
            return new GamesResponseDto
            {
                Id = games.Id,
                Name = games.Name,
                Console = games.Console,
                TimesPlayed = games.TimesPlayed,
                PlayedToday = games.PlayedToday
            };
        }
        
    }
}