namespace targil13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
                public static int Much(int[] a)
        {
            int max = -1;
            int count = 0;
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] > max)
                    max = a[i];
            }
            for (int i = 0;i<a.Length;i++)
            {
                if (a[i] == max)
                    count++;
            }
            return count;
        }
    }
}
