namespace modul_2_dars_7.Models;

public class Transports
{
    public Guid AirLineId { get; set; }
    public string Brand { get; set; }
    public string Country { get; set; }
    public int NumPlanes { get; set; }
    public int Destinatoins { get; set; }
    public string CEO { get; set; }
    public  string Name { get; set; }

    public Transports(string nickName)
    {
        Console.WriteLine("Transport Ctor ishladi");
    }
}
