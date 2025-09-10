using System;

namespace Calculator1
{
    class Program
    {

        static int[] NumberInput()
        {
            Console.WriteLine("Enter a number: ");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter another number: ");
            int num2 = Convert.ToInt32(Console.ReadLine());
            int[] input = { num1, num2 };
            return input;
        }


        static string Operation()
        {
            Console.WriteLine("Enter the operation to be performed (Add, subtract,multiply, divide)");

            string option = Console.ReadLine().ToLower();
            return option;

        }


        static void calculation(string option, int[] input)
        {
            float result;

            switch (option)
            {
                case "add":
                    result = input[0] + input[1];
                    Console.WriteLine($"THe sum is {result}");
                    break;

                case "subtract":
                    if (input[0] > input[1])
                    {
                        result = input[0] - input[1];
                    }
                    else
                    {
                        result = input[1] - input[0];
                    }
                    Console.WriteLine($"The difference is {result}");
                    break;

                case "multiply":
                    result = input[0] * input[1];
                    Console.WriteLine($"THe product is {result}");
                    break;

                case "divide":
                    if (input[0] == 0 || input[1] == 0)
                    {
                        Console.WriteLine("Invalid input detected");
                    }
                    else
                    {
                        result = input[0] / input[1];
                        Console.WriteLine($"Your quotient is {result}");
                    }

                    break;

                default:
                    Console.WriteLine("Invalid input sorrry");
                    break;



            }
        }
        static void Main(string[] args)
        {
            string ans = Console.ReadLine().ToLower();
            do
            {
                int[] input = NumberInput();
                string option = Operation();
                calculation(option, input);

                Console.WriteLine("Do wish to perform another operation?(yes/no)");

                ans = Console.ReadLine().ToLower();


            }while (ans == "yes");


        }
    }

}
