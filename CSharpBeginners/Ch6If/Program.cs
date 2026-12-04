

/* Ch6 THE IF DECISION STATEMENT

Q: = operator
assignment 

Q: == operator
An evalutation. True or false

Q: if statement
If true, run the code inside the {}. If false, check else if etc. 

Q: Use {} after if
If > 2 lines of code 

Q: else if statements
additional conditions. Runs until one is true.
If true, it will not check the rest of the else if statements.

Q: a last else
"CATCH ALL", if non of the others are true 

Q: choose multiple if || else if
if >1 condition can be true --> if
if only 1 condition can be true --> choose if

Q: scope
{inside scope} out of scope.

EX: scope 
    { int x=5; 
        { int y=3;
        Console.WriteLine(x+y); // 8
        }
    Console.WriteLine(x+y); // error, y is out of scope
    }

Q: concatenation
Adding strings using +

Q: ternary operator ?
if/else in one row. 

Q: string interpolation
Console.WriteLine($"You entered {userValue}, therefore you won a {message}");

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

            // TERNARY OPERATOR, IF conditions are < 2 
            string message = (userValue == "1") ? "boat" : "strand of lint"; // if userValue == 1 --> "boat", else --> "strand of lint"
           
            //Console.Write("You won a "); 
            //Console.Write(message); 
            //Console.Write("."); 
            //Console.WriteLine("You won a {0}", message);

            // STRING INTERPOLATION
            Console.WriteLine($"You entered {userValue}, therefore you won a {message}", userValue, message);
            Console.ReadLine(); 
        }
    }   
}
