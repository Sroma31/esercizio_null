namespace esercizio_null
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double? num1=null;
            double? num2= 3.444;

            double? num3, num4;

            num3 = num1?? 10.10;

            Console.WriteLine(num3);
            num4= num2?? 15.15;
            Console.WriteLine(num4);
            Console.ReadLine();
            


        }
    }
}
