
// 3-UNDERSTANDING YOU FIRST C# PROGRAM
// "using": import in Java. Does not import anything. Classes are already in .NET
using System;  //"System": namespace. Foundation classes in .NET. Has Console, Math, DateTime
using System.Collections.Generic; // Has List, Dictionary
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelloWorld{ // namespace --> 2 files can have the same name
    class Program {
        static void Main(string[] args) { 

            Console.WriteLine("Hello World!"); // Console, from .NET. Has methods WriteLine and ReadLine 
            Console.WriteLine("Hello!"); Console.WriteLine("Hello!");  // OK in C#
            //Console.ReadLine();

        }
    }
}








