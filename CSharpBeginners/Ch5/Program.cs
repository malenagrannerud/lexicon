

/* 5-DATA TYPES AND VARIABLES



// - declare a variable
// - choose data type for a variable
// - initialize a variable


*/


// Q: variable
// bucket in memory for holding a value. 

// Q: declaire a var
// telling compiler size of the bucket

// Q: memory space for a varible bucket
// .Net runtime space. 


using System; 
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelloWorld { 
    class Program {
        static void Main(string[] args){
/*
            int x = 7; // assign 7 into the bucket named x
            int y = x + 3;  //
            Console.WriteLine(y); // retrieve y
            Console.ReadLine();  // used as: wait for user
    */
            Console.WriteLine( "Whats ur name?"); 
            Console.Write("Type ur first name ");
            string myFirstName; 
            myFirstName = Console.ReadLine(); 

            string myLastName; 
            Console.Write("Type ur last name:  ");
            myLastName = Console.ReadLine(); 

            Console.WriteLine("Hello, " + myFirstName + " " + myLastName); 
            Console.ReadLine(); 









        }
        
    }
}
