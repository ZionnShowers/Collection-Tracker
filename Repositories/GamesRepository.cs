using games_api.Data;
using games_api.Models;
using Microsoft.EntityFrameworkCore;


namespace api.Repositories
{
    public class GamesRepository : IGamesRepository
    {

        private readonly AppDbContext _db;

        public GamesRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<List<Games>> GetAllAsync()
        {
            return await _db.Games.ToListAsync();
        }

        public async Task<Games?> GetByIdAsync(int id)
        {
            return await _db.Games.FindAsync(id);
        }

        public async Task<Games> AddAsync(Games games)
        {
            _db.Games.Add(games);
            await _db.SaveChangesAsync();
            return games;
        }

        public async Task UpdateAsync(Games games)
        {
            _db.Games.Update(games);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Games games)
        {
            _db.Games.Remove(games);
            await _db.SaveChangesAsync();
        }
    }
}