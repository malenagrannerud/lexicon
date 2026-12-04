

namespace Decisions {
    class Program {
        static void Main(string[] args){     
            Console.WriteLine("BOBS BIG GIVEAWAY!");
            Console.Write("Choose a door: 1, 2, or 3: ");
            string userValue = Console.ReadLine();

            if (userValue == "1"){
                string message = "You won a new car!";
                Console.WriteLine(message);   
            }
            else if (userValue == "2"){
                string message = "You won a new boat!"; 
                Console.WriteLine(message);  

            }
            else if (userValue == "3"){
                string message = "You won a new boat!";
                Console.WriteLine("You won a new cat!");   
            }
            else { // "CATCH ALL", if non of the others are true 
                string message= "Sorry, we didn't understand. You lose!";
                Console.WriteLine(message);   
            }     






        }
    }   
}
