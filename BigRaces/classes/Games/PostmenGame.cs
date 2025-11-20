namespace BigRaces.classes.Games
{
    public class PostmenGame : Game
    {
        public override string Name => "Почтальоны";
        public override void Play(List<Team> teams)
        {
            Team winner = GetRandomTeam(teams);
            var score = GenerateScore();
            Console.WriteLine($"Играем в {Name}. Команда {winner.Name} получает {score} очков");
        }
    }
}
