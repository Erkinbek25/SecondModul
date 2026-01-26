namespace modul_2_dars_8;

public class PhoneService : IPhoneService
{
    public Guid PhoneID { get; set; }
    public string PhoneModel { get; set; }
    public int Weight { get; set; }
    public string Battery { get; set; }
    public string ScreenSize { get; set; }
    public decimal Price { get; set; }
}
