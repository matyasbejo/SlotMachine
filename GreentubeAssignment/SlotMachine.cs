using GreentubeAssignment.RandomProviders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GreentubeAssignment
{
    public class SlotMachine
    {
        List<Reel> reels;
        Dictionary<ReelItems, int> payoutPerReelItem;
        IRandomGenerator randomGenerator;

        public int RemainingSpins { get; private set; }

        int remainingFreeSpins;
        int runningTotal;
        double pricePerSpin = 1;

        public SlotMachine(IEnumerable<Reel> reels, IDictionary<ReelItems, int> payoutPerReelItem, IRandomGenerator random)
        {
            ArgumentNullException.ThrowIfNull(payoutPerReelItem, nameof(payoutPerReelItem));
            ArgumentNullException.ThrowIfNull(random, nameof(random));

            if (payoutPerReelItem.Count != (Enum.GetValues<ReelItems>().Length - 2))
            {
                throw new ArgumentException("One or more definition missing from payout table", nameof(payoutPerReelItem));
            }

            if (reels == null || reels.Count() != 3)
            {
                throw new ArgumentException("Slot machine must have 3 reels.");
            }

            this.reels = reels.ToList();
            this.payoutPerReelItem = payoutPerReelItem.ToDictionary();
            this.randomGenerator = random;
        }

        public string Spin(Player player)
        {
            ArgumentNullException.ThrowIfNull(player, nameof(player));
            if (!canMachineSpin())
            {
                throw new Exception("Machine does not have any games left!");
            }
            checkAndDecreaseMachineSpins();

            List<ReelItems> spinResult = generateSpinResult();

            runningTotal += CheckAndGeneratePayout(spinResult);
            this.remainingFreeSpins += CheckAndGenerateFreeSpin(spinResult);

            return $"{spinResult[0]}\t{spinResult[1]}\t{spinResult[2]}\t Running total: {runningTotal}\tRemaining games: {RemainingSpins}\tFree spins: {remainingFreeSpins}";
        }

        public string Payout(Player player)
        {
            ArgumentNullException.ThrowIfNull(player, nameof(player));

            player.Balance += runningTotal;
            int payout = runningTotal;
            runningTotal = 0;

            return $"Player cashed out with a total payout of {payout}. New balance: {player.Balance}";
        }   

        List<ReelItems> generateSpinResult()
        {
            List<ReelItems> spinResult = new List<ReelItems>();
            foreach (var reel in reels)
            {
                int randomIndex = randomGenerator.GetRandomInt(0, reel.Layout.Count);
                ReelItems spinnedItem = reel.Layout[randomIndex];
                spinResult.Add(spinnedItem);
            }
            return spinResult;
        }

        public int CheckAndGeneratePayout(IEnumerable<ReelItems> spinResult)
        {
            ArgumentNullException.ThrowIfNull(spinResult, nameof(spinResult));
            bool isJokerWin = spinResult.Distinct().Count() == 2 && spinResult.Contains(ReelItems.Joker) && !spinResult.Contains(ReelItems.Star);
            bool isFullWin = spinResult.Distinct().Count() == 1 && !spinResult.Contains(ReelItems.Joker) && !spinResult.Contains(ReelItems.Star);

            if (isFullWin || isJokerWin)
            {
                ReelItems winningItem = spinResult.Distinct().Where(reelItem => reelItem != ReelItems.Joker).FirstOrDefault();
                return payoutPerReelItem[winningItem];
            }
            return 0;
        }

        public int CheckAndGenerateFreeSpin(IEnumerable<ReelItems> spinResult)
        {
            ArgumentNullException.ThrowIfNull(spinResult, nameof(spinResult));
            if (spinResult.Contains(ReelItems.Star))
            {
                int starsCount = spinResult.Count(reelItem => reelItem == ReelItems.Star);
                switch (starsCount)
                {
                    case 2:
                        return 5;
                    case 3:
                        return 20;
                    default:
                        return 0;
                }
            }
            return 0;
        }

        public double InsertCoins(double amount)
        {
            if(amount < pricePerSpin)
            {
                throw new Exception("Inserted amount is less than the price per spin.");
            
            }
            RemainingSpins = Convert.ToInt32(Math.Floor(amount / pricePerSpin));
            return amount % pricePerSpin;
        }

        void checkAndDecreaseMachineSpins()
        {
            if (remainingFreeSpins > 0)
            {
                remainingFreeSpins--;
                Console.WriteLine("Machine used a free spin");
            }
            else
            {
                RemainingSpins--;
            }
        }

        bool canMachineSpin()
        {
            if (this.RemainingSpins == 0)
            {
                return false;
            }
            return true;
        }

        void chargePlayer(Player player)
        {
            if (player.FreeSpins > 0)
            {
                player.FreeSpins--;
                Console.WriteLine("Player used a free spin.");
            }
            else
            {
                player.Balance -= pricePerSpin;
            }
        }
    }
}
