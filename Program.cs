namespace Interface_Lanter_Carson
{
    internal class Program
    {
        static void Main(string[] args)
        {//creating GameObject
            Game myGame = new Game("M", "SOULSBORNE", "BloodBorne");
            Console.WriteLine(myGame.Describe());
            myGame.PlayGame();
            //Creating game onject
            Movie myMovie = new Movie("R", "Horror/thriller", "Saw 3");
            Console.WriteLine(myMovie.Describe());
            myMovie.PlayMovie();
        }
    }
}
