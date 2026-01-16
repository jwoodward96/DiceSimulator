using System;

namespace DiceSimulator
{
    /*
     * Name: Jacob Woodward
     * Class: DiceRoller
     * Description:
     * This class is responsible for simulating the rolling of two six-sided dice.
     * It rolls the dice a specified number of times, tracks how often each possible
     * dice total (2–12) occurs, and returns the results in an integer array.
     */
    public class DiceRoller
    {
        /*
         * Method: RollDice
         * Parameters:
         *   numberOfRolls - the number of times the dice should be rolled
         * Returns:
         *   An integer array where each index represents how many times a dice total occurred
         */
        public int[] RollDice(int numberOfRolls)
        {
            // Create an array to store results for dice totals 2 through 12 (11 possible totals)
            int[] results = new int[11];

            // Create a Random object to generate random dice values
            Random random = new Random();

            // Loop once for each dice roll
            for (int i = 0; i < numberOfRolls; i++)
            {
                // Roll the first die (values 1–6)
                int die1 = random.Next(1, 7);

                // Roll the second die (values 1–6)
                int die2 = random.Next(1, 7);

                // Add the two dice together to get the total
                int sum = die1 + die2;

                // Increment the count for this dice total
                // Subtract 2 because array index 0 represents dice total 2
                results[sum - 2]++;
            }

            // Return the array containing all dice roll results
            return results;
        }
    }
}

