using Microsoft.EntityFrameworkCore;
using PSXMaster.Database;
using PSXMaster.Database.Tables;

namespace PSXMaster.Common;
public static class GameRepository
{
    public static async Task<List<QueueGames>> GetAllAsync()
    {
        using (var db = new PSXMasterDbContext())
        {
            return await Queries.GetAllGamesQueryAsync(db).ToListAsync();
        }
    }

    public static async Task<bool> AddIfNotExistsAsync(string gameId, string title, string? link)
    {
        using (var db = new PSXMasterDbContext())
        {
            if (await Queries.GetGameByIdAndTitleQueryAsync(db, gameId, title).AnyAsync())
            {
                return false;
            }

            await db.QueueGames.AddAsync(new QueueGames
            {
                GameId = gameId,
                Title = title,
                Link = link
            });
            await db.SaveChangesAsync();
            return true;
        }
    }

    public static async Task<bool> UpdateAsync(int id, string gameId, string title, string? link)
    {
        using (var db = new PSXMasterDbContext())
        {
            var game = await Queries.GetGameByIdQueryAsync(db, id).FirstOrDefaultAsync();
            if (game == null)
            {
                return false;
            }

            game.GameId = gameId;
            game.Title = title;
            game.Link = link;
            await db.SaveChangesAsync();
            return true;
        }
    }

    public static async Task DeleteAsync(IEnumerable<int> ids)
    {
        using (var db = new PSXMasterDbContext())
        {
            foreach (var id in ids)
            {
                var game = await Queries.GetGameByIdQueryAsync(db, id).FirstOrDefaultAsync();
                if (game != null)
                {
                    db.QueueGames.Remove(game);
                }
            }

            await db.SaveChangesAsync();
        }
    }
}
