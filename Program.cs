using System;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("How many dice rolls would you like to simulate?");
        int rolls = int.Parse(Console.ReadLine());

        Console.WriteLine($"You entered: {rolls}");

        // Create simulator object and run simulation
        DiceSimulator simulator = new DiceSimulator();
        int[] totals = simulator.SimulateRolls(rolls);

        // Print histogram
        for (int i = 0; i < totals.Length; i++)
        {
            double percent = (double)totals[i] / rolls * 100;
            int stars = (int)percent; // truncates decimals
            string bar = new string('*', stars);

            Console.WriteLine($"{i + 2}: {bar}");
        }
    }
}

internal class DiceSimulator
{
    public int[] SimulateRolls(int rolls)
    {
        int[] totals = new int[11];
        Random diceRoller = new Random();

        int rolling = 0;
        while (rolling < rolls)
        {
            int dice1 = diceRoller.Next(1, 7);
            int dice2 = diceRoller.Next(1, 7);
            int sum = dice1 + dice2;

            totals[sum - 2]++;
            rolling++;
        }

        return totals;
    }
}
