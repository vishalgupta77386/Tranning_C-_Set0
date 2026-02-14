using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Traning_c__set0
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1) Program to print Fibonacci series up to n terms

            //Console.WriteLine("Enter the number : ");
            //int num = Convert.ToInt32(Console.ReadLine());

            //int a = 0;
            //int b = 1;

            //for(int i = 0; i <= num; i++)
            //{
            //    int c = a + b;
            //    Console.WriteLine("Values C : " + c);

            //    a = b;
            //    b = c;   
            //}


            // 2) Program to check whether the number is Armstrong Number or not.
            //Hint: Armstrong number is sum of cube of digits equal to the number itself.
            //e.g.: 371 is Armstrong. 33 + 73 + 13 = 371

            //Console.WriteLine("Enter the number : ");
            //int num = Convert.ToInt32(Console.ReadLine());

            //int temp, digits , sum = 0;

            //temp = num;

            //while(temp > 0)
            //{
            //    digits = temp % 10;   
            //    sum = sum + (digits * digits * digits);   
            //    temp = temp / 10; 
            //}

            //if(sum == temp)
            //{
            //    Console.WriteLine("This is an armstrong Number ");
            //} else
            //{
            //    Console.WriteLine("Not a armstrong number");
            //}



            // 3) Program to check whether the two strings are anagram or not.
            //Hint: both strings should contain equal count of each characters.


            //Console.WriteLine("Enter the String1 : ");
            //string str1 = Console.ReadLine();

            //Console.WriteLine("Enter the String2 : ");
            //string str2 = Console.ReadLine();

            //char[] arr1 = str1.ToLower().ToCharArray();
            //char[] arr2 = str2.ToLower().ToCharArray();

            //Array.Sort(arr1);
            //Array.Sort(arr2);

            //string sortStr1 = new string(arr1);
            //string sortStr2 = new string(arr2);

            //if(sortStr1 == sortStr2)
            //{
            //    Console.WriteLine("String are anagram");
            //}
            //else
            //{
            //    Console.WriteLine("string not a anagram");
            //}



            //4) Program to check whether the number is Prime Number or not.

            //Console.WriteLine("Enter the number : ");
            //int num = Convert.ToInt32(Console.ReadLine());

            //int count = 0;

            //for(int i = 1; i <= num; i++)
            //{
            //    if(num % i == 0)
            //    {
            //        count++;
            //    }
            //}

            //if(count == 2)
            //{
            //    Console.WriteLine("This is a Prime Number ");
            //}else
            //{
            //    Console.WriteLine("Not a Prime Number");
            //}


            // 5) Program to reverse a number.

            //    Console.WriteLine("Enter the number ");
            //    int Number = Convert.ToInt32(Console.ReadLine());

            //    int digit, reverse = 0;

            //    while(Number > 0)
            //    {
            //        digit = Number % 10;
            //        reverse = reverse * 10 + digit;
            //        Number = Number / 10;
            //    }

            //    Console.WriteLine("Reverse number " + reverse);



            // 6) Program to print Factorial Number up to n terms.

            //Console.WriteLine("Enter the number : ");
            //int Number = Convert.ToInt32(Console.ReadLine());

            //int fact = 1;

            //while(Number > 0)
            //{
            //    fact = fact * Number;
            //    Number--;
            //}
            //Console.WriteLine("Factorial number : " + fact);
        }
    }
}
