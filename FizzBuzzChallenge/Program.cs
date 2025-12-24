using System;


namespace FizzBuzzChallenge
{
    class Program
    {
        static void Main(string[] args)
        {

            bool validNumberAcquired = false;
            int userNumber = 0;

            while (validNumberAcquired == false)
            {
                
                try
                {
                    Console.WriteLine("Please enter an integer");
                    userNumber = int.Parse(Console.ReadLine());

                    validNumberAcquired = true;
                }
                catch (Exception)
                {
                    Console.WriteLine("The input you've selected is invalid. Please try again");
                }
            }

            Console.WriteLine($"You have selected the number {userNumber}");

            Console.WriteLine(WordFinder(userNumber));

            
        }

        public static string WordFinder(int number)
        {

            string word = "";

            if (number % 3 == 0 && number % 5 == 0)
            {
                word = "fizzbuzz";
            }
            else if (number % 5 == 0)
            {
                word = "buzz";
            }
            else if (number % 3 == 0)
            {
                word = "fizz";
            }
            else
            {
                word = $"{number} is not divisible by 3 or 5";
            }

            return word;
        }
    }
}
