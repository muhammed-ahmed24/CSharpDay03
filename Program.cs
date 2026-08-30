using System;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace Day03CSharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Problem01
            try
            {
                Console.Write("Enter a number: ");
                string Input = Console.ReadLine();

                int number1 = int.Parse(Input);
                int number2 = Convert.ToInt32(Input );

                Console.WriteLine("Using Parse: " + number1);
                Console.WriteLine("Using Convert: " + number2);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Invalid input");
            }
            #endregion

            #region Question01
            /*
             The difference is how they handle null:
                int.Parse(null) throws an ArgumentNullException
                Convert.ToInt32(null) returns 0 and does not throw an exception
             */
            #endregion

            #region Problem02
            Console.Write("Enter a number: ");
            string input = Console.ReadLine();

            int number;

            if (int.TryParse(input, out number))
            {
                Console.WriteLine("The number is: " + number);
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid integer.");
            }

            #endregion

            #region Question02
            //            TryParse is better for user input because users may enter invalid data.
            //            Parse throws an exception if the input is invalid, while TryParse simply returns false instead of throwing an exception.
            #endregion

            #region Problem03

            object obj;

            obj = 10;
            Console.WriteLine("Integer Hash Code: " + obj.GetHashCode());

            obj = "Ahmed";
            Console.WriteLine("String Hash Code: " + obj.GetHashCode());

            obj = 15.5;
            Console.WriteLine("Double Hash Code: " + obj.GetHashCode());

            #endregion

            #region Question03
            //GetHashCode() : helps find and organize objects efficiently in hash - based collections.
            #endregion

            #region Problem04
            Person p1 = new Person();
            p1.Name = "Ahmed";

            Person p2 = p1;

            p2.Name = "Mohamed";

            Console.WriteLine(p1.Name);
            Console.WriteLine(p2.Name);
            #endregion

            #region Question04
            /*
             Reference equality checks whether two references point to the exact same object in memory, not just whether their values are equal.
             */
            #endregion

            #region Problem05

            string text = "Hello";

            Console.WriteLine("Before: " + text);
            Console.WriteLine("Hash Code Before: " + text.GetHashCode());

            text = text + " Hi Willy";

            Console.WriteLine("After: " + text);
            Console.WriteLine("Hash Code After: " + text.GetHashCode());

            #endregion

            #region Question05
            /*
             A string is immutable, which means its content cannot be changed after it is created 
                because its an array of characters that is fixed in memory.
            */
            #endregion

            #region Problem06
            StringBuilder sb = new StringBuilder("Hi");

            Console.WriteLine("Before: " + sb);
            Console.WriteLine("Hash Code Before: " + sb.GetHashCode());

            sb.Append(" Willy");

            Console.WriteLine("After: " + sb);
            Console.WriteLine("Hash Code After: " + sb.GetHashCode());

            #endregion

            #region Question06
            /*
             StringBuilder is mutable, which means its content can be modified without creating a new StringBuilder object every time.
            */
            #endregion

            #region Question07
            /*
             StringBuilder is faster for large-scale string modifications because it is mutable,
                so it can change its content without creating a new object for every modification.
             */
            #endregion

            #region Problem07
            Console.Write("Enter first number: ");
            int input1 = int.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            int input2 = int.Parse(Console.ReadLine());

     
            Console.WriteLine("Sum is " + (input1 + input2));

     
            Console.WriteLine(string.Format("Sum is {0}", input1 + input2));

        
            Console.WriteLine($"Sum is {input1 + input2}");
            #endregion

            #region Question08
            /*
             String interpolation $ is generally the most commonly preferred method in modern C# because it is simpler, cleaner, and easier to read.
             */
            #endregion

            #region Problem08
            StringBuilder sb1 = new StringBuilder("Hello");

            // Append
            sb1.Append(" World");
            Console.WriteLine("After Append: " + sb1);

            // Replace
            sb1.Replace("World", "Willy");
            Console.WriteLine("After Replace: " + sb1);

            // Insert
            sb1.Insert(6, "Hi ");
            Console.WriteLine("After Insert: " + sb1);

            // Remove
            sb1.Remove(6, 3);
            Console.WriteLine("After Remove: " + sb1);

            #endregion

            #region Question09
            /*
             StringBuilder is mutable, so methods like Append(), Replace(), Insert(), and Remove() can modify its content without creating a new StringBuilder object each time.

              A string is immutable, so changing it creates a new string.
             */
            #endregion
        }
    }
    class Person
    {
        public string Name;
    }
}
