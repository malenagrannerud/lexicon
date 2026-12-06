/* CH 4-CREATING YOU FIRST C# PROGRAM

Q: C# case sensitive
Small and capital letter not the same





*/


using System; 
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelloWorld
{ 
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");
            // Console.WriteLine(Hello World!); no " " for strings --> build error
            // console.WriteLine("Hello World!"); --> build error, "C" in console must be capitalized
    

        }
        // Console.ReadLine();  Out of scope (Main) --> build error. 
        
    }
}


