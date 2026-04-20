using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface_Lanter_Carson
{
    class Movie : IGenre
    {
        public string Esrb { get; set; }
        public string Genre { get; set; }
        public string Title { get; set; }
    

        public Movie(string esrbParam, string genreParam, string titleParam)
        {
            Esrb = esrbParam;
            Genre = genreParam;
            Title = titleParam;
        }

        public void PlayMovie() 
        {
            Console.WriteLine($"{Title} is starting, Shhhh!");
        }
        public string Describe()
        {
            return $"The Movie, {Title} is a {Genre} moviel, rated {Esrb}";
        }
    }
}

