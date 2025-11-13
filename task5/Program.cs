namespace task5
{
    using System;

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            // --- FOR LOOP ---
            int n = 10;
            int sum = 0;
            for (int i = 0; i <= n; i++)
            {
                sum += i;
            }
            Console.WriteLine($"The sum is {sum}");

            // --- WHILE LOOP ---
            int i2 = 1;
            while (i2 <= n)
            {
                if (i2 % 4 == 0)
                {
                    i2++;
                    continue;
                }
                if (i2 == 15)
                {
                    break;
                }
                Console.WriteLine(i2);
                i2++;
            }

            // --- FOREACH LOOP ---
            int[] arr = { 1, 2, 3, 4, 5 };
            int total = 0;
            foreach (int num in arr)
            {
                total += num;
            }
            Console.WriteLine($"Sum of all array elements: {total}");
        }
    }
}
