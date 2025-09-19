namespace tongcacphantu
{
    internal class Program
    {
        static void Main()
        {
            int[] number = [1, 2, 3, 4, 5];
            Console.WriteLine(number[0]);
            Console.WriteLine(number[2]);
            Console.WriteLine(number[3]);
            int total = 0;
            for (int i = 0; i < number.Length; i++)
            {
                total += number[i];
            }
            Console.WriteLine(total.ToString());
        }
    }
}
