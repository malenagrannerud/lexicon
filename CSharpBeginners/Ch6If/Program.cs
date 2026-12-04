


 /* Ch6 THE IF DECISION STATEMENT
  
  
  
  */




namespace Decisions {
    class Program {
        static void Main(string[] args){     
            Console.WriteLine("BOBS BIG GIVEAWAY!");
            Console.Write("Choose a door: 1, 2, or 3: ");
            string userValue = Console.ReadLine();

            string message; 

            if (userValue == "1"){
                message = "You won a new car!"; // IF ONLY ONE LINE, REMOVE CURLY BRACES
            }
            else if (userValue == "2"){
                message = "You won a new boat!"; 
                 

            }
            else if (userValue == "3"){
                message = "You won a new cat!";
                 
            }
            else { // "CATCH ALL", if non of the others are true 
                message = "Sorry, we didn't understand.";
                message = "You loose!"; 
                message += "You loose"; 
            }    



            Console.WriteLine(message);  // message must be in scope 
            Console.ReadLine();    






        }
    }   
}
