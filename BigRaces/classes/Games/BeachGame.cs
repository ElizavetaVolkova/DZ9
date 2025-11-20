namespace BigRaces.classes.Games
{
    public class BeachGame : Game
    {
        public override string Name => "Пляж";
        public override void Play(List<Team> teams)
        {
            Team winner = GetRandomTeam(teams);
            var score = GenerateScore();
            Console.WriteLine($"Играем в {Name}. Команда {winner.Name} получает {score} очков");
        }
    }
}
