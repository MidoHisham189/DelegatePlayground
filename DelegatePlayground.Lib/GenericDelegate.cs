using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegatePlayground.Lib
{
    public class GenericDelegate
    {
        public delegate T Transformer<T>(T arg);


        public static void Transform<T>(T[] array, Transformer<T> transformer)
        {
            for(int i = 0; i < array.Length; i++)
            {
                array[i] = transformer(array[i]);
            }
        }


        public static void Run()
        {
            int[] numbers = { 1, 2, 3, 4, 5 };
            Transform(numbers, x => x * x);
            Console.WriteLine(string.Join(", ", numbers));
            string[] words = { "hello", "world" };
            Transform(words, s => s.ToUpper());
            Console.WriteLine(string.Join(", ", words));
        }
    }
}
