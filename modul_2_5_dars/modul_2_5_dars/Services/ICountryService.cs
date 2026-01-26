
using modul_2_5_dars.Models;

namespace modul_2_5_dars.Services;


public interface ICountryService
{
    public Guid AddCountry (Country country);
    public bool UpdateCountry (Country country);
    public bool DeleteCountry (Guid CountryId);
    public Country? GetCountryById (Guid CountryId);
    public List<Country> GetAllCountries ();



}
