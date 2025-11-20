using BigRaces.classes;
namespace BigRaces.interfaces
{
    public interface IGame
    {
        void Play(List<Team> teams);
        string Name { get; }
    }
}

