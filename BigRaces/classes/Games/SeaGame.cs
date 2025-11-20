namespace BigRaces.classes.Games
{
    internal class SeaGame : Game
    {
        public override string Name => "Море";
        public override void Play(List<Team> teams)
        {
            Team winner = GetRandomTeam(teams);
            var score = GenerateScore();
            Console.WriteLine($"Играем в {Name}. Команда {winner.Name} получает {score} очков");
        }
    }
}
