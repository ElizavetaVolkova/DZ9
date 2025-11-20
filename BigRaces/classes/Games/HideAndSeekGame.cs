using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BigRaces.classes.Games
{
    internal class HideAndSeekGame : Game
    {
        public override string Name => "Прятки";
        public override void Play(List<Team> teams)
        {
            Team winner = GetRandomTeam(teams);
            var score = GenerateScore();
            Console.WriteLine($"Играем в {Name}. Команда {winner.Name} получает {score} очков");
        }
    }
}
