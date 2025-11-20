namespace BigRaces.classes.Games
{
    public class MousetrapGame : Game
    {
        public override string Name => "Мышеловка";
        public override void Play(List<Team> teams)
        {
            Team winner = GetRandomTeam(teams);
            int score = GenerateScore();
            Console.WriteLine($"Играем в {Name}. Команда {winner.Name} получает {score} очков");
        }
    }
}

