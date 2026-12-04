

using System; // System: slipper skriva System.Console....
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelloWorld{ 
    class Program {
        static void Main(string[] args) {
            
            // 1. Create containers for X, Y, N
            int X=0, Y=0, N=0;

            // 2. Assign X, Y, N 
            Console.WriteLine("Enter [X Y N], 1<=X && X<Y && Y<=N && N<=100 ");
            string inputString = Console.ReadLine(); 
            
            Console.WriteLine();
            Console.WriteLine("CHECK inputString FORMATTING");
            for(int i=0; i<inputString.Length; i++){ // inputString --> array of 'c','h','a','r','s' (OBS, inget null i slutet)
                Console.Write("'" + inputString[i] + "',"); // Ex. inputString = [2 30 40]-->  '2',' ','3','0',' ','4','0'
            }
            Console.WriteLine();
            Console.WriteLine("END CHECK inputString FORMATTING");
            Console.WriteLine();
            
            string [] splittedString = inputString.Split(' '); // Split(), splits a string by separators --> substrings
            
            Console.WriteLine();
            Console.WriteLine("CHECK Split()");
            for(int i=0; i<splittedString.Length; i++){ 
                Console.Write("[" + splittedString[i] + "]");
            }
            Console.WriteLine();
            Console.WriteLine("END CHECK Split()");
            Console.WriteLine();

            Console.WriteLine($"You entered [{inputString}] ", inputString);
            Console.ReadLine(); 

            X = int.Parse(splittedString[0]); // Converts a string to an int
            Y = int.Parse(splittedString[1]);
            N = int.Parse(splittedString[2]);

            /*
            if(1<=X && X<Y && Y<=N && N<=100) {
                Console.WriteLine(" Input is valid ");
            } else {
                Console.WriteLine(", Input is invalid - please try again. ");
                return; 
            }
            */

            // 3. Print numbers from 1 to N 
                // If the number is divisible by X, replace it with Fizz
                // If the number is divisible by Y, replace it with Buzz
                // If the number is divisible by both X and Y, replace it with FizzBuzz
                // 4. Print the numbers 1-N with a new line after each
            for(int i = 1; i <= N; i++) {
                if (i%X==0 && i%Y== 0) Console.WriteLine("FizzBuzz");
                else if (i % X == 0) Console.WriteLine("Fizz");
                else if (i % Y == 0) Console.WriteLine("Buzz");
                else Console.WriteLine(i); 
            }
            // 5. Try with Kattis example inputs
        }
    }
}




