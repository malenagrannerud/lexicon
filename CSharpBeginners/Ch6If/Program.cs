


/* Ch6 THE IF DECISION STATEMENT

Q: = operator
assignment 

Q: == operator
An evalutation. True or false

Q: if statement
If true, run the code inside the {}. If false, skip it.

Q: Use {} after if
If > 2 lines of code 

Q: else if
additional conditions. Runs if previous is false.
If true, it will not check the rest of the else if statements.

Q: else
All other cases

Q: scope
Inside {} is in scope. Outside is out of scope.

Q: concatenation
Adding sting using +


if, else if, else

  
  
*/

namespace Decisions {
    class Program {
        static void Main(string[] args){ 
            /*    
            Console.WriteLine("BOBS BIG GIVEAWAY!");
            Console.Write("Choose a door: 1, 2, or 3: ");
            string userValue = Console.ReadLine();

            

            string message; // scope: inside all {} and inside them.. 

            if (userValue == "1")
                message = "You won a new car!"; 
            else if (userValue == "2")
                message = "You won a new boat!"; 
            else if (userValue == "3")
                message = "You won a new cat!";
            else { // "CATCH ALL", if non of the others are true 
                message = "Sorry, we didn't understand. ";
                message += "You loose"; //message=message+you
            }    
            Console.WriteLine(message);  // message must be in scope 
            Console.ReadLine();   
            */ 

            Console.WriteLine("BOBS BIG GIVEAWAY!");
            Console.Write("Choose a door: 1, 2, or 3: ");
            string userValue = Console.ReadLine();

            string message = (userValue == "1") ? "boat" : "strand of lint";
           
            //Console.Write("You won a "); 
            //Console.Write(message); 
            //Console.Write("."); 
            //Console.WriteLine("You won a {0}", message);

            Console.WriteLine("You entered {0}, therefore you won a {1}", userValue, message);
            Console.ReadLine(); 




        }
    }   
}
