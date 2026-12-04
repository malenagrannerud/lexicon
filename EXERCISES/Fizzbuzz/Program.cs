







using System; // System: slipper skriva System.Console....
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelloWorld{ 
    class Program
    {
        static void Main(string[] args) {
            
            // 1. Create container for X, Y, N
            int X=0, Y=0, N=0 ;

            // 2. Assign X, Y, N 
            Console.WriteLine("Enter [X Y N], 1<=X && X<Y && Y<=N && N<=100 ");
            string input = Console.ReadLine(); 
            
            /* Double check how input is formatted */
            for(int i=0; i<input.Length; i++){ // string --> a char of chars. Ex. '20'|' '|'30'|' '|'100'
                Console.Write(input[i]);
            }
            Console.WriteLine();
            
            
            string [] splits = input.Split(' '); // Split(), splits a string containing separators into substrings

            

            X = int.Parse(splits[0]);
            Y = int.Parse(splits[1]);
            N = int.Parse(splits[2]);

            /*
            if(1<=X && X<Y && Y<=N && N<=100) {
                Console.WriteLine(" Input is valid ");
            } else {
                Console.WriteLine(", Input is invalid - please try again. ");
                return; 
            }
            */

            // 3. Loopa från 1-N
                // Om talet är delbart med X, byt talet till Fizz
                // Om talet är delbart med Y, byt talet till Buzz
                // Om talet är delbart med X och Y, byt talet till FizzBuzz
                // 4. Skriv ut talen 1-N med new line efter varje
            
            for(int i = 1; i <= N; i++) {
                if (i%X==0 && i%Y== 0) Console.WriteLine("FizzBuzz");
                else if (i % X == 0) Console.WriteLine("Fizz");
                else if (i % Y == 0) Console.WriteLine("Buzz");
                else Console.WriteLine(i); 
            }
            // 5. Testa med exemeplena
        }
    }
}




