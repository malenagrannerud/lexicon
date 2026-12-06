
/* CH 3-UNDERSTANDING YOU FIRST C# PROGRAM

Q: Learn C#, two parts
1-C# syntax
2-Prebuilt functionality, .NET framework

Q: class library in .NET
Foundational: maths, string, dates, display etc 

Q: runtime library in .NET
Runs inside of this. Low level deitails 

*/
using System; // System: slipper skriva System.Console....
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelloWorld{ // "namespace" 
    class Program {
        static void Main(string[] args){
            Console.WriteLine("Hello      World!"); // OK in C#
            Console.WriteLine("Hello!");Console.WriteLine("Hello!"); // OK in C#
            Console.ReadLine(); // Wait for input before execution. 

        }
    }
}
