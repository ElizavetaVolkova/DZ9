using BigRaces.classes;
using BigRaces.classes.Games;
namespace BigRaces
{
    class Program
    {
        public static void Main() 
        {
            BigRace bigRace = new BigRace();
            bigRace.AddTeam(new Team("Россия"));
            bigRace.AddTeam(new Team("Франция"));
            bigRace.AddTeam(new Team("Китай"));
            bigRace.AddTeam(new Team("Казахстан"));
            bigRace.AddGame(new BeachGame());
            bigRace.AddGame(new MousetrapGame());
            bigRace.AddGame(new SeaGame());
            bigRace.AddGame(new FishingGame());
            bigRace.AddGame(new PostmenGame());
            bigRace.AddGame(new SlideGame());
            bigRace.AddGame(new HideAndSeekGame());
            bigRace.StartCompetition();
        }
        
    }

}

