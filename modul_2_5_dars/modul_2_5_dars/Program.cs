using modul_2_5_dars.Models;
using modul_2_5_dars.Services;

namespace modul_2_5_dars
{
    internal class Program
    {
        static void Main(string[] args)
        {


            ICountryService countryService = new CountryService();

            Country country = new Country()
            {
                Name = "Uzbekistan",
                Area = "447400 km²",
                Population = "36 million"
            };


            Guid countryId = countryService.AddCountry(country);


        } 
    }
}
