using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int sum = 0;
            Console.WriteLine("enter the number of asize");
            int size = Convert.ToInt32(Console.ReadLine());
            int[] arr = new int[size];
            for(int i=0;i<size;i++)
            {
                Console.WriteLine("enter the element");
                arr[i]=Convert.ToInt32(Console.ReadLine());
            }
            for(int i=0;i<size;i++)
            {
                Console.WriteLine("the element at index {0} is {1}",i,arr[i]);
            }
            for(int i=0;i<size;i++)
            {
                
                sum += arr[i];

             
            }
            Console.WriteLine("the sum of array is {0}", sum);
        }
    }
}
