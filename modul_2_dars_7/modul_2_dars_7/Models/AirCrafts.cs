namespace modul_2_dars_7.Models;

public class AirCrafts : Transports
{
	public AirCrafts(string nickName ) : base(nickName)
    {
		Name = nickName; 
        Console.WriteLine("Aircarft Ctor ishladi");
	}
}
