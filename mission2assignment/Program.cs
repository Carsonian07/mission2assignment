using mission2assignment;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the dice throwing simulator!");
        Console.WriteLine("How many dice rolls would you like to simulate?");

        string input = Console.ReadLine();
        int numberOfRolls = int.Parse(input);

        DiceRoller roller = new DiceRoller();
        int[] results = roller.RollDice(numberOfRolls);

        Console.WriteLine();
        Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
        Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
        Console.WriteLine($"Total number of rolls = {numberOfRolls}.");
        Console.WriteLine();

        for (int sum = 2; sum <= 12; sum++)
        {
            double percentage = (double)results[sum] / numberOfRolls * 100;
            int stars = (int)percentage;

            Console.Write($"{sum}: ");

            for (int i = 0; i < stars; i++)
            {
                Console.Write("*");
            }

            Console.WriteLine();
        }

        Console.WriteLine();
        Console.WriteLine("Thank you for using the dice throwing simulator. Goodbye!");
        Console.ReadKey();
    }
}