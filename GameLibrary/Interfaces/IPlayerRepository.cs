using GameLibrary.Models;

namespace GameLibrary.Interfaces;

public interface IPlayerRepository
{
    List<Player> Load();
    void Save(IEnumerable<Player> players);
}