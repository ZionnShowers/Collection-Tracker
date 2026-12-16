using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using games_api.Models;

namespace api.Repositories
{
    public interface IGamesRepository
    {
        Task<List<Games>> GetAllAsync();
        Task <Games?> GetByIdAsync(int id);
        Task <Games> AddAsync(Games games);
        Task UpdateAsync (Games games);
        Task DeleteAsync (Games games);
    }
}