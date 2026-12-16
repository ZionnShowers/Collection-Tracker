using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using api.dtos;

namespace api.Services
{
    public interface IGamesServices
    {
        Task<List<GamesResponseDto>> GetAllAsync();
        Task<GamesResponseDto?> GetByIdAsync(int id); 
        Task<GamesResponseDto> CreateAsync(CreateGamesDto request);
        Task<GamesResponseDto?> UpdateAsync(int id, UpdateGamesDto request);
        Task<bool> DeleteAsync(int id);
    }
}