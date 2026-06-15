using GreentubeAssignment;
using GreentubeAssignment.RandomProviders;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;

namespace GreentubeAssignment
{
    internal class Program
    {

        #region Reel definitions

        static List<ReelItems> reelLayout1 = new List<ReelItems> {
            ReelItems.King, ReelItems.Queen, ReelItems.Jack, ReelItems.Ten, ReelItems.Joker,
            ReelItems.Ace, ReelItems.King, ReelItems.Queen, ReelItems.Jack, ReelItems.Ten,
            ReelItems.Jack, ReelItems.Ten, ReelItems.Star, ReelItems.Ace, ReelItems.King,
            ReelItems.Queen, ReelItems.Jack, ReelItems.Ten, ReelItems.Jack, ReelItems.Queen };

        static List<ReelItems> reelLayout2 = new List<ReelItems> {
            ReelItems.Ten, ReelItems.Jack, ReelItems.Queen, ReelItems.Ace, ReelItems.King,
            ReelItems.Jack, ReelItems.Ten, ReelItems.Queen, ReelItems.Joker, ReelItems.Ten,
            ReelItems.Star, ReelItems.Queen, ReelItems.Jack, ReelItems.Ace, ReelItems.King,
            ReelItems.Star, ReelItems.Ten, ReelItems.Queen, ReelItems.King, ReelItems.Jack };

        static List<ReelItems> reelLayout3 = new List<ReelItems> {
            ReelItems.Star, ReelItems.Ace, ReelItems.Queen, ReelItems.Jack, ReelItems.Ten,
            ReelItems.Jack, ReelItems.Queen, ReelItems.King, ReelItems.Star, ReelItems.Ten,
            ReelItems.King, ReelItems.Joker, ReelItems.Ten, ReelItems.Queen, ReelItems.King,
            ReelItems.Ace, ReelItems.Jack, ReelItems.Ten, ReelItems.Jack, ReelItems.Ten };

        static Dictionary<ReelItems, int> payoutPerReelItem = new Dictionary<ReelItems, int> {
            { ReelItems.Ace, 50 },
            { ReelItems.King, 25 },
            { ReelItems.Queen, 15 },
            { ReelItems.Jack, 8 },
            { ReelItems.Ten, 8 }
        };

        #endregion

        static void Main(string[] args)
        {
            List<Reel> reels = new List<Reel> { new Reel(reelLayout1), new Reel(reelLayout2), new Reel(reelLayout3) }; 

            IRandomGenerator cryptographyRandomGenerator = new CryptographyRandomGenerator();
            SlotMachine slotMachine = new SlotMachine(reels, payoutPerReelItem, cryptographyRandomGenerator); 
            Player player = new Player("John Doe", 3000);

            Console.WriteLine("Welcome to the machine!");

            double startingBalance = player.Balance;
            bool continueGame;
            do {
                while (true)
                {
                    try
                    {
                        Console.Write("Insert coins to start playing: ");
                        double coins = double.Parse(Console.ReadLine());
                        player.InsertCoins(slotMachine, coins);
                        break;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Invalid input, try again.");
                    }
                }

                try 
                {
                    int totalSpinCounter = 0;
                    var spinsPayedFor = slotMachine.RemainingSpins;
                    while (slotMachine.RemainingSpins > 0)
                    {
                        Console.WriteLine(slotMachine.Spin(player));
                        totalSpinCounter++;
                    }
                    Console.WriteLine($"Game ended, spins payed for: {spinsPayedFor}, total number of spins: {totalSpinCounter}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error during spinning, current game stops.");
                    Console.WriteLine($"{ex.Message}{ex.StackTrace}");
                }

                try
                {
                    Console.WriteLine(slotMachine.Payout(player));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error during payout, game ends: {ex.Message}{ex.StackTrace}");
                    break;
                }

                string input;
                do
                {
                    Console.Write("Do you want to continue playing? (y/n) ");
                    input = Console.ReadLine().ToLower();
                } while(input != "y" && input != "n");
                continueGame = input == "y";
            } while(continueGame);

            Console.WriteLine($"Game ended. Starting balance: {startingBalance} Closing balance: {player.Balance}");
        }

        public static double SimulateSpins(SlotMachine slotMachine, int sampleSize = 100_000_000)
        {
            ArgumentNullException.ThrowIfNull(slotMachine, nameof(slotMachine));

            Player player = new Player("Test Player", sampleSize);

            for (int i = 0; i < sampleSize; i++)
            {
                Console.WriteLine(slotMachine.Spin(player));
            }

            player.Balance = 0;
            slotMachine.Payout(player);

            return (double)player.Balance / sampleSize;
        }

        public static double SimulateFreeSpinsRatio(SlotMachine slotMachine, int sampleSize = 100_000_000)
        {
            ArgumentNullException.ThrowIfNull(slotMachine, nameof(slotMachine));

            Player player = new Player("Test Player", sampleSize);
            int freeSpinCount = 0;

            for (int i = 0; i < sampleSize; i++)
            {
                Console.WriteLine(slotMachine.Spin(player));
                if (player.FreeSpins > 0)
                {
                    freeSpinCount++;
                    player.FreeSpins = 0;
                }
            }

            return (double)freeSpinCount / sampleSize;
        }
    }
}
