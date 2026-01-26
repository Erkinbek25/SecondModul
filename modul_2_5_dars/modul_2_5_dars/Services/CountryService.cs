using modul_2_5_dars.Models;

namespace modul_2_5_dars.Services;

public class CountryService : ICountryService
{

    List<Country> Countries;
    
    public CountryService()
    {
        Countries = new List<Country>();
    }
    Guid ICountryService.AddCountry(Country country)
    {
        country.CountryId = Guid.NewGuid();
        Countries.Add(country);
        return country.CountryId;
    }

    bool ICountryService.DeleteCountry(Guid countryId)
    {
        foreach( var country in Countries)
        {
            if (country.CountryId == countryId)
            {
                Countries.Remove(country);
                return true;
            }
        }
        return false;
    }

    List<Country> ICountryService.GetAllCountries()
    {
        return Countries;
    }

    Country ICountryService.GetCountryById(Guid CountryId)
    {
        foreach ( var country in Countries)
        {
            if (country.CountryId == CountryId)
            {
                return country;
            }
        }
        return null;
    }

    bool ICountryService.UpdateCountry(Country country)
    {
        foreach ( var existingCountry in Countries)
        {
            if (existingCountry.CountryId == country.CountryId)
            {
                existingCountry.Name = country.Name;
                existingCountry.Area = country.Area;
                existingCountry.Population = country.Population;

            }
            return true;
        }
        return false;
    }
}
