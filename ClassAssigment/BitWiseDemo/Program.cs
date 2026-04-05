namespace BitWiseDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            int a = 5;int b = 6;
            Console.WriteLine($"Before Swap A:{a}:{b}");
            Swap(ref a,ref b);
            Console.WriteLine($"After Swap A:{a}:{b}");

        }


      static  void Swap(ref int a, ref int b)
        {
            //a =a^ b;
            //b =b^ a;
            //a =a^ b;
            a= a + b;
            b= a -b;
            a = a -b;

        }
    }
}
