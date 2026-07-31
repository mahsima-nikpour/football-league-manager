using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FinalProject2.Models;

namespace FinalProject2.Extensions
{
    public static class ListExtensions
    {
        private static readonly Random Rng = new Random();
        public static List<T> Shuffle<T>(this IEnumerable<T> list)
        {
            var resultList = new List<T>(list);
            int n = resultList.Count;
            while (n > 1)
            {
                n--;
                int k = Rng.Next(n + 1);          
                T value = resultList[k];
                resultList[k] = resultList[n];
                resultList[n] = value;
            }

            return resultList;
        }
    
    }
}
