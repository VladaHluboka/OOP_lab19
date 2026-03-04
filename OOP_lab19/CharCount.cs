using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_lab19
{
    internal class CharCount
    {
        public Dictionary<char, int> CountChars(string str)
        {
            var counts = new Dictionary<char, int>();

            foreach (char c in str)
            {
                if (counts.ContainsKey(c))
                {
                    counts[c]++;
                }
                else
                {
                    counts[c] = 1;
                }
            }
            return counts;
        }
    }
}
