namespace modul_2_dars_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var notificationService = GetNotification();
            notificationService.SendNotification();


        }




        public static IPhoneService GetNotification()
        {
            IPhoneService ApplephoneService = new AppleService();
            IPhoneService SamsungphoneService = new SamsungService();
            IPhoneService XiaomiphoneService = new XiaomiService();
            return SamsungphoneService;
        }
    }
}
