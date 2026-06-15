using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace GreentubeAssignment.RandomProviders
{
    public class CryptographyRandomGenerator : IRandomGenerator
    {
        public int GetRandomInt(int minValueInclusive, int maxValueExclusive)
        {
            return RandomNumberGenerator.GetInt32(minValueInclusive, maxValueExclusive);
        }
    }
}
