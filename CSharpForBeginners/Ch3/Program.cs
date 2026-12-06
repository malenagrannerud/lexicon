
/* CH 3-UNDERSTANDING YOU FIRST C# PROGRAM

Q: Learn C#, two parts
1-C# syntax
2-Prebuilt functionality, .NET framework

Q: class library in .NET
Foundational: maths, string, dates, display etc 

Q: runtime library in .NET
Runs inside of this. Low level deitails 

Q: member accessor operator ".")
Access metods,properties, fields of a class or object



*/
using System; // System: slipper skriva System.Console....
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelloWorld{ // "namespace" way of organizing code 
    class Program {
        static void Main(string[] args){ // "1st codeblock" main. 1st method that starts a program
            Console.WriteLine("Hello      World!"); // OK in C#. Whitespace inisde a string. Outside --> ignored
            Console.WriteLine("Hello!");Console.WriteLine("Hello!"); // OK in C# since a statement ends w ; 
            Console.ReadLine(); // Wait for input before execution. 

        }
    }
}
