using BigRaces.interfaces;
namespace BigRaces.classes
{
    public class BigRace
    {
        private List<Team> teams = new List<Team>();
        private List<IGame> games = new List<IGame>();
        public void AddTeam(Team team) => teams.Add(team);
        public void AddGame(IGame game) => games.Add(game);
        public void StartCompetition()
        {
            Console.WriteLine("Начинаются Большие Гонки!");

            foreach (var game in games)
            {
                game.Play(teams);
            }
            Console.WriteLine("Большие Гонки завершены!");
        }
    }
}

