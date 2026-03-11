namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int[] numbers = { 1, 6, 19, 53, 22, 71, 67 };
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //  numbers[i] = numbers[i] + 3;

            //}
            //Console.WriteLine(numbers);



            //zad2
            //int[] numbers = { 6, 24, 92, 75, 13 };
            //numbers[0] = numbers[0] * 2;
            //numbers[numbers.Length -1] = numbers[numbers.Length -1] *2;
            //Console.WriteLine(numbers);

            //zad3 
            //int[] numbers = { 8, 43, 14, 85, 89, 50 };
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //  if (numbers [i] % 2 == 0)
            //{
            //  Console.WriteLine(numbers[i] + ",");
            //}
            //}

            //zad4
            int[] numbers = { 1, 0, 46, 3, 0, 23, 94, 0, 5 };
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] == 0 && i > 0)
                {
                    numbers[i] = numbers [i - 1] *2;   
                }
            }
            Console.WriteLine(numbers);

        }
    }
}
