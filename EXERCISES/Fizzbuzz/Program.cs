

namespace FizzBuzz{ 
    class Program {
        static void Main(string[] args) {

            Console.WriteLine("\nWELCOME TO FIZZBUZZ\n");
            
            // 1. READ USERS INPUT X Y N AS A STRING
            Console.Write("Enter [X Y N] as (1 ≤ X) & (X < Y) & (Y ≤ N) & (N ≤ 100): ");
            string inputString = Console.ReadLine(); 
            Console.WriteLine();

            // TestInteriorOfAString(inputString);

            // 2. SPLIT THE STRING IN 3 SUBSTRINGS
            string[] arrayOfSubstrings = inputString.Split(' '); // splits a string by ' '  --> substrings
            if (arrayOfSubstrings.Length != 3){
                Console.WriteLine("Enter exactly three numbers: X Y N");
            return;
            }
            // TestSplit("22 33 44");
            // TestSplit("22 100 100");
            // TestSplit(inputString); 
           
            
            // 3. CONVERT EACH SUBSTRING TO AN INT 
            int x = int.Parse(arrayOfSubstrings[0]); 
            int y = int.Parse(arrayOfSubstrings[1]);
            int n = int.Parse(arrayOfSubstrings[2]);

            // 4. CHECK IF INPUT NRS FOLLOWS PATTERN (1 ≤ X) & ... 
            bool okPattern = IsIntPatternValid(x, y, n); 
            if (!okPattern){
                Console.WriteLine("Not correct pattern of ints [X Y N]"); 
                return; 
            }

            // 5. PRINT FIZZ BUZZ 
            Console.WriteLine("-----------------------"); 
            PrintFizzBuzz(x, y, n);   
        }



        // ************** HELPER METHODS ******************
        static bool IsIntPatternValid(int x, int y, int n){
            return 1 <= x && x < y && y <= n && n <= 100; 
        }


        // LOGIC: returns the word for one number. 
        static string FizzBuzzWord(int i, int x, int y){
            if (i % x == 0 && i % y == 0) return "FizzBuzz";   // check FizzBuzz first, else caught by Fizz
            if (i % x == 0) return "Fizz";
            if (i % y == 0) return "Buzz";
            return i.ToString();
        }

        // loops from 1 to n and prints each word
        static void PrintFizzBuzz(int x, int y, int n){
            for (int i = 1; i <= n; i++){
            Console.WriteLine(FizzBuzzWord(i, x, y));
            }
        }
        
        // ************** LEARNING TEST METHODS ******************
        static void TestInteriorOfAString(string input){
            Console.WriteLine("TTTTTTTTTTTTTTTTTTT"); 
            Console.WriteLine("\nTest how a string variable looks like: ");
            for( int i = 0; i < input.Length; i++ ){ // (OBS, inget null i slutet)
                Console.WriteLine($"i = {i} '{input[i]}'  ");
            }
        }

        static void TestSplit(string input){
            Console.WriteLine("TTTTTTTTTTTTTTTTTTT"); 
            Console.WriteLine("\nVerify so Split() work as intended");
            string[] arrayOfParts = input.Split(' '); 

            for(int i=  0; i < arrayOfParts.Length; i++){ 
                Console.WriteLine($"Substring nr {i + 1}: [{arrayOfParts[i]}]");
            }
            Console.WriteLine("-----------------------"); 
        }
    }
}




