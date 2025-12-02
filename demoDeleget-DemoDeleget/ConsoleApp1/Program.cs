namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            namefunDeleget reference;
            reference = new namefunDeleget(NAMEFUN.upperchair);
            reference += new namefunDeleget(NAMEFUN.lowerchair);
            int result=reference.Invoke("YoHanaA");
            Console.WriteLine(result);

        }
    }    
}
