using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreentubeAssignment
{
    public class Player(string name, int startingBalance)
    {
        public string Name { get; } = name;
        public double Balance { get; set; } = startingBalance;
        public int FreeSpins { get; set; } = 0;

        public void InsertCoins(SlotMachine machine, double amount)
        {
            if (amount > Balance)
            {
                throw new Exception("Player exceeds balance, when paying the machine.");
            }

            Balance -= amount;
            try
            {
                double change = machine.InsertCoins(amount);
                Balance += change;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Coin insertion failed, refunding player.");
                Balance += amount;
            }
        }
    }
}
