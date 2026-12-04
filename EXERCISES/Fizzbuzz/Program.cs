







using System; // System: slipper skriva System.Console....
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelloWorld{ 
    class Program
    {
        static void Main(string[] args) {
            Console.WriteLine("WELCOME TO FIZZBUZZ");




            // 1. Skapa plats för 3 tal
            int X, Y, N;

            // 2. Läs in varje tal

            Console.WriteLine("Pick [X Y N] (1 ≤ X < Y ≤ N ≤ 100)");
            string input = Console.ReadLine(); // String inpput is a char array. Ex. '20'|' '|'30'|' '|'40'
            string [] splits = input.Split(' '); // delar upp input där '' finns

            X  = int.Parse(splits[0]);
            Y = int.Parse(splits[1]);
            N = int.Parse(splits[2]);


            Console.WriteLine("You picked: X = " + X + ", Y = " + Y + ", N = " + N);

                

        
            
            




            
    
        

          //3. Loopa från 1-N
    // Om talet är delbart med X, byt talet till Fizz
    // Om talet är delbart med Y, byt talet till Buzz
    // Om talet är delbart med X och Y, byt talet till FizzBuzz
// 4. Skriv ut talen 1-N med new line efter varje
// 5. Testa med exemeplena

//6. Kolla så att (1 ≤ X < Y ≤ N ≤ 100) stämmer 

        }

        
    }
}




