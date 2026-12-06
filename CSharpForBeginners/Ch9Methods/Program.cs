
/* CH 9 METHODS

Q: method
Code inside { }, allow us to call it

Q: Use of methods
Organize code, deliminate, encapsulation





*/


using System; // System: slipper skriva System.Console....
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleMethod{  
    class Program
    {
        static void Main(string[] args){
            
            // Call HelloWorld method
            HelloWorld(); 
            Console.ReadLine();
            

        }

        private static void HelloWorld()
        {
            Console.WriteLine("Hello world!"); 
        }


    }
}