namespace c__project_game
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Random rnd = new Random();
            int numberToGuess = rnd.Next(1, 101);
            int guess = 0;
            int attempts = 0;
            Console.WriteLine("Guess the nmber between 1 and 100!");

            while (guess !=numberToGuess)
            {

                Console.Write("enter your guess");
                guess = int.Parse(Console.ReadLine());
                attempts++;
                if (guess<numberToGuess)
                {
					Console.WriteLine(" too low try again");

				}
                else if (guess>numberToGuess)
                {

                    Console.WriteLine(" too high! try again");
                }   
                else
                {
					Console.WriteLine($"Congratulations! you guessed it in{attempts} attempts");

				}

                 
            }






		}
    }
}
