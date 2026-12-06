
/* CH8 UNDERSTANDING ARRAYS

Q: Array
Collection of data.
Bucket in the memory that holds values

Q: Why array



*/

namespace HelloWorld{ 
    class Program{

        static void Main(string[] args){
            Console.WriteLine("Hello World!");
            /*
            // Create an array of ints with 5 values
            int[] numbers = new int[5]; 

            // Assign each element
            numbers[0] = 4; // access one element
            numbers[1] = 8; 
            numbers[2] = 15; 
            numbers[3] = 16; 
            numbers[4] = 23; 

            // Acces info in array
            Console.WriteLine(numbers[1]); // print 2nd element
            Console.WriteLine(numbers.Length); // get lenth
            Console.WriteLine(numbers[5]); // indexoutofbound error
            Console.ReadLine(); 
            
            int[] numbers = new int [] { 4, 8, 5, 16, 23, 42};  // assign rigt away
            */

            // Let compiler find nr of fields
            string[] names = new string[] {"Eddie ", "Alex ", "Ann ", "James "}; 

            /*
            // Print content of array w for loop 
            for (int i = 0; i < names.Length; i++){
                Console.WriteLine(names[i]);
            }
            Console.ReadLine(); 
            


            // Print content of array w foreach
            foreach ( String name in names ){
                Console.Write(name);
            }
            Console.ReadLine(); 
            */

            // Reverse the words of an array (string of chars)
            string zig = "You can get what you want out of life " +  
            " if you help others getting what they want. "; 

            char[] charArray = zig.ToCharArray(); // Helper method to split each character in String up 
            Array.Reverse(charArray); // utility method 


            foreach (char zigChar in charArray){
                Console.Write(zigChar);
            }
            Console.ReadLine(); 


        }
    }
}

