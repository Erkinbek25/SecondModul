namespace Lesson1;

internal class Producs
{
    public Guid ProducId { get; set; }
    public string Name { get; set; }
    public int Price { get; set; }
    public int PhoneNumber { get; set; }
    public string Email { get; set; }


    //override public string ToString()
    //{
    //    return $"ID : {ProducId}\n N : {Name}\n P : {Price}\nPN : {PhoneNumber}\n E : {Email}";
    //}

    public int GetFullNameLength()
    {
        return Name.Length;
    }

    public void HelloG13()
    {
        Console.WriteLine("Hello G13 from Pruducs class");

    }

    public void PrintAllInfo() 
    {
        Console.WriteLine($"ID : {ProducId}\n N : {Name}\n P : {Price}\nPN : {PhoneNumber}\n E : {Email}");
    }

}


