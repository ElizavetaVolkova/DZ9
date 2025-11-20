using BigRaces.interfaces;
using BigRaces.classes;
namespace BigRaces.classes.Games;
public abstract class Game : IGame
{
    private static Random random = new Random();
    public abstract string Name { get; }
    public abstract void Play(List<Team> teams);

    protected int GenerateScore()
    {
        return random.Next(1, 101);
    }
    protected Team GetRandomTeam(List<Team> teams)
    {
        return teams[random.Next(teams.Count)];
    }
}
