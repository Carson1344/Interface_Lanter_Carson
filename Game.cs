using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Lanter_Carson
{
    class Game : IGenre
    {//sets get and set option
        public string Esrb { get; set; }
        public string Genre { get; set; }
        public string Title { get; set; }
        

        public void PlayGame()
        {
            Console.WriteLine($"{Title} is starting! Game ON!");
        }

        public Game(string esrbParam, string genreParam, string titleParam)
        {
            Esrb = esrbParam;
            Genre = genreParam;
            Title = titleParam;
        }

        public string Describe()
        {
            return $"{Title} is a {Genre} game, rated {Esrb}!";
        }
    }
}
