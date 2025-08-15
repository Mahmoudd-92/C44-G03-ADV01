using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment 
{
    public static class EvenNumbers
    {
        public static List<int> GetEvenNumbers(List<int> numbers)
        {
            var evens = new List<int>();
            foreach (var n in numbers)
            {
                if (n % 2 == 0)
                    evens.Add(n);
            }
            return evens;
        }
    }
}