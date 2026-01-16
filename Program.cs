using System;

namespace DiceSimulator
{
    /*
     * Name: Jacob Woodward
     * Class: Program
     * Description:
     * This program simulates rolling two six-sided dice a user-specific number
     * of times. It collects input from the user, calls the DiceRoller class to
     * perform the simulation, and displays the results as a percentage-based
     * histogram using asterisks (*).
     */
    class Program
    {
        /*
         * Method: Main
         * Description:
         * This is the main entry point of the program. It handles user interaction,
         * input validation, output formatting, and displays the final simulation
         * results.
         */
        static void Main(string[] args)
        {
            // Display a welcome message to the user
            Console.WriteLine("Welcome to the dice throwing simulator!");

            // Ask the user how many dice rolls they want to simulate
            Console.Write("How many dice rolls would you like to simulate? ");

            int numberOfRolls;

            // Validate user input to ensure a valid whole number is entered
            // The loop continues until the user enters a valid integer
            while (!int.TryParse(Console.ReadLine(), out numberOfRolls))
            {
                Console.Write("Please enter a valid whole number: ");
            }

            // Create a DiceRoller object to handle the dice rolling logic
            DiceRoller roller = new DiceRoller();

            // Roll the dice the specified number of times and store the results
            int[] results = roller.RollDice(numberOfRolls);

            // Display headers for the simulation results
            Console.WriteLine();
            Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
            Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
            Console.WriteLine($"Total number of rolls = {numberOfRolls}.");
            Console.WriteLine();

            // Loop through each possible dice total (2–12)
            for (int i = 0; i < results.Length; i++)
            {
                // Convert the array index to the actual dice total
                int diceTotal = i + 2;

                // Calculate the percentage of times this dice total occurred
                int percentage = (results[i] * 100) / numberOfRolls;

                // Print the dice total label
                Console.Write($"{diceTotal}: ");

                // Print one asterisk for each percentage point
                for (int j = 0; j < percentage; j++)
                {
                    Console.Write("*");
                }

                // Move to the next line for the next dice total
                Console.WriteLine();
            }

            // Display a closing message once the simulation is complete
            Console.WriteLine("Thank you for using the dice throwing simulator. Goodbye!");
        }
    }
}

