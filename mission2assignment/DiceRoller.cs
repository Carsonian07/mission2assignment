using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace mission2assignment
{
    internal class DiceRoller
    {
        public int[] RollDice(int numberOfRolls)
        {
            int[] results = new int[13]; // 13 because it starts at 0 so 13 will go up to 12
            Random rand = new Random();

            for (int i = 0; i < numberOfRolls; i++)
            {
                int die1 = rand.Next(1, 7);
                int die2 = rand.Next(1, 7);
                int sum = die1 + die2;

                results[sum]++;
            }
            return results; 
        }
    }
}
