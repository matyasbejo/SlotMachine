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
        public IList<ReelItems> Layout { get; private set; }

        public Reel(IList<ReelItems> layout)
        {
            if(layout.Count != 20)
            {
                throw new ArgumentException("Reel layout must contain exactly 20 items.");
            }
            this.Layout = layout;
        }
    }
}
