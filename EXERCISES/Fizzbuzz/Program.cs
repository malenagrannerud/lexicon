







using System; // System: slipper skriva System.Console....
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelloWorld{ 
    class Program
    {
        static void Main(string[] args) {

            // 1. Skapa plats för 3 tal
            int [] inputArray = new int[3];  // inputArray[0] = X, inputArray[1] = Y, inputArray[2] = N     
            

            // 2. Läs in varje tal
            Console.WriteLine("Välj X, Y och N, mellanslag mellan varje tal ");
            int X = Convert.ToInt32(Console.ReadLine());
            int Y = Convert.ToInt32(Console.ReadLine());
            int N = Convert.ToInt32(Console.ReadLine());

            

            for (int i = 0; i < 4; i++){
                Console.WriteLine(inputArray[i]);
            }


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




