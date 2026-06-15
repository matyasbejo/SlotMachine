using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace GreentubeAssignment
{
    public class Reel
    {
        IList<ReelItems> layout;

        public Reel(IList<ReelItems> layout)
        {
            if(layout.Count != 20)
            {
                throw new ArgumentException("Reel layout must contain exactly 20 items.");
            }
            this.layout = layout;
        }

        public ReelItems GetRandomItemFromReel()
        {
            int index = RandomNumberGenerator.GetInt32(0, layout.Count); //gets random from OS directly, does not depend on seed like System.Random
            return layout[index];
        }
    }
}
