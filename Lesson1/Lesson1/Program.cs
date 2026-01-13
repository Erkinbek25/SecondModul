namespace Lesson1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Producs produc = new Producs();

            produc.ProducId = Guid.NewGuid();
            produc.Name = "Iphone";  
            produc.Price = 1500;
            produc.PhoneNumber = 123456789;
            produc.Email = "hasanoverkinbek1@gmail.com";
            produc.PrintAllInfo();
            Console.WriteLine( produc.GetFullNameLength());

            // produc.HelloG13();



            //Console.WriteLine(produc);



        }
    }
}
