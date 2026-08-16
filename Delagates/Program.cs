using System;
 
namespace Delagates
{
    public delegate void Calculation(int a, int b); //This is our Delegate // return type must same as of Method name

    internal class Program
    {
        public static void Addition(int a, int b)
        {
            int c = a + b;
            Console.WriteLine("Addition       :  " + c);
        }

        public static void Subtraction(int a, int b)
        {
            int c = a - b;
            Console.WriteLine("Subtraction    :  " + c);
        }

        public static void Multiplication(int a, int b)
        {
            int c = a * b;
            Console.WriteLine("Multiplication :  " + c);
        }

        public static void Division(int a, int b)
        {
            int c = a / b;
            Console.WriteLine("Division       :  " + c);
        }

        static void Main(string[] args)
        {
            Calculation obj = new Calculation(Program.Addition);
            obj.Invoke(20, 10);

            obj = Addition;
            obj(100, 20);

            obj = Subtraction;
            obj(100, 20);

            obj = Multiplication;
            obj(100, 20);

            obj = Division;
            obj(100, 20);

            Console.WriteLine("\nOr\n");

            Calculation obj1 = new Calculation(Program.Subtraction);
            obj1.Invoke(20, 10);

            Calculation obj3 = new Calculation(Program.Multiplication);
            obj3.Invoke(20, 10);

            Calculation obj4 = new Calculation(Program.Division);
            obj4.Invoke(20, 10);


            Program.Addition(90, 10); // or alwo we use like this
            Console.ReadLine();
        }
    }
}
