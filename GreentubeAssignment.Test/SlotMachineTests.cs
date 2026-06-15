using GreentubeAssignment.RandomProviders;
using NUnit.Framework;

namespace GreentubeAssignment.Test
{
    [TestFixture]
    public class SlotMachineTests
    {
        #region Reel definitions

        //these are the same layouts as in the main program. I redefined them here, to make sure the tests are not dependending on the main program. A quick solution would have been to make the main program layouts static.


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

        SlotMachine slotMachine;

        [SetUp]
        public void Setup()
        {
            List<Reel> reels = new List<Reel> { new Reel(reelLayout1), new Reel(reelLayout2), new Reel(reelLayout3) };
            IRandomGenerator cryptographyRandomGenerator = new CryptographyRandomGenerator();
            slotMachine = new SlotMachine(reels, payoutPerReelItem, cryptographyRandomGenerator);
        }

        [Test, TestCaseSource(typeof(CheckAndGenerateFullWinTestData), nameof(CheckAndGenerateFullWinTestData.TestCases))]
        public void CheckAndGenerateFullWinTest(string TestCaseName, List<ReelItems> reelItems, int expectedPayout)
        {
            Assert.That(slotMachine.CheckAndGeneratePayout(reelItems), Is.EqualTo(expectedPayout));
        }

        [Test, TestCaseSource(typeof(CheckAndGenerateJokerWinTestData), nameof(CheckAndGenerateJokerWinTestData.TestCases))]
        public void CheckAndGenerateJokerWinTest(string TestCaseName, List<ReelItems> reelItems, int expectedPayout)
        {
            Assert.That(slotMachine.CheckAndGeneratePayout(reelItems), Is.EqualTo(expectedPayout));
        }

        [Test, TestCaseSource(typeof(CheckAndGenerateFreeSpinTestData), nameof(CheckAndGenerateFreeSpinTestData.TestCases))]
        public void CheckAndGenerateFreeSpinTests(string TestCaseName, List<ReelItems> reelItems, int expectedFreeSpins)
        {
            Assert.That(slotMachine.CheckAndGenerateFreeSpin(reelItems), Is.EqualTo(expectedFreeSpins));
        }
    }
    internal class CheckAndGenerateFullWinTestData
    {
        public static IEnumerable<object[]> TestCases()
        {
            yield return new object[] { "3Ace", new List<ReelItems> { ReelItems.Ace, ReelItems.Ace, ReelItems.Ace }, 50 };
            yield return new object[] { "3King", new List<ReelItems> { ReelItems.King, ReelItems.King, ReelItems.King }, 25 };
            yield return new object[] { "3Queen", new List<ReelItems> { ReelItems.Queen, ReelItems.Queen, ReelItems.Queen }, 15 };
            yield return new object[] { "3Jack", new List<ReelItems> { ReelItems.Jack, ReelItems.Jack, ReelItems.Jack }, 8 };
            yield return new object[] { "3Ten", new List<ReelItems> { ReelItems.Ten, ReelItems.Ten, ReelItems.Ten }, 8 };
        }
    }

    internal class CheckAndGenerateJokerWinTestData
    {
        public static IEnumerable<object[]> TestCases()
        {
            yield return new object[] { "2Ace1Joker", new List<ReelItems> { ReelItems.Joker, ReelItems.Ace, ReelItems.Ace }, 50 };
            yield return new object[] { "1Ace2Joker", new List<ReelItems> { ReelItems.Joker, ReelItems.Joker, ReelItems.Ace }, 50 };
            yield return new object[] { "2King1Joker", new List<ReelItems> { ReelItems.Joker, ReelItems.King, ReelItems.King }, 25 };
            yield return new object[] { "1King2Joker", new List<ReelItems> { ReelItems.Joker, ReelItems.Joker, ReelItems.King }, 25 };
            yield return new object[] { "2Queen1Joker", new List<ReelItems> { ReelItems.Joker, ReelItems.Queen, ReelItems.Queen }, 15 };
            yield return new object[] { "1Queen2Joker", new List<ReelItems> { ReelItems.Joker, ReelItems.Joker, ReelItems.Queen }, 15 };
            yield return new object[] { "2Jack1Joker", new List<ReelItems> { ReelItems.Joker, ReelItems.Jack, ReelItems.Jack }, 8 };
            yield return new object[] { "1Jack2Joker", new List<ReelItems> { ReelItems.Joker, ReelItems.Joker, ReelItems.Jack }, 8 };
            yield return new object[] { "2Ten1Joker", new List<ReelItems> { ReelItems.Joker, ReelItems.Ten, ReelItems.Ten }, 8 };
            yield return new object[] { "1Ten2Joker", new List<ReelItems> { ReelItems.Joker, ReelItems.Joker, ReelItems.Ten }, 8 };
            yield return new object[] { "1King1Queen1Ten", new List<ReelItems> { ReelItems.King, ReelItems.Queen, ReelItems.Ten }, 0 };
        }
    }

    internal class CheckAndGenerateFreeSpinTestData
    {
        public static IEnumerable<object[]> TestCases()
        {
            yield return new object[] { "1King1Queen1Ten", new List<ReelItems> { ReelItems.King, ReelItems.Queen, ReelItems.Ten }, 0 };
            yield return new object[] { "1King2Star", new List<ReelItems> { ReelItems.King, ReelItems.Star, ReelItems.Star }, 5 };
            yield return new object[] { "3Star", new List<ReelItems> { ReelItems.Star, ReelItems.Star, ReelItems.Star }, 20 };
        }
    }
}
