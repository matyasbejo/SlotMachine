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
        public int Balance { get; set; } = startingBalance;
        public int FreeSpins { get; set; } = 0;
    }
}
