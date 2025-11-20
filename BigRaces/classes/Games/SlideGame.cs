using BigRaces.classes.Games;
namespace BigRaces.classes
{
    public class SlideGame : Game
    {
        public override string Name => "Горка";
        public override void Play(List<Team> teams)
        {
            Team winner = GetRandomTeam(teams);
            int score = GenerateScore();
            Console.WriteLine($"Играем в {Name}. Команда {winner.Name} получает {score} очков");
        }
    }
}
