namespace modul_2_dars_7.Models;

public class AirLine : AirCrafts
{
    public AirLine(string nickName) : base(nickName)
    {
        Name = nickName;
        Console.WriteLine("AirLine Ctor ishladi");
    }

    //public void Foo()
    //{
    //    Console.WriteLine("Foo non static");
    //}

    //public static void Bar()
    //{
    //    Console.WriteLine("Bar static");
    //}


}
