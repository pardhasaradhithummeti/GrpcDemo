using IndianCity;

namespace GrpcCityService
{
    public class CityData
    {
        public static List<City> cityList = new List<City>
        {
             new City{Id=1,Name="Hyderabad",StateName="Telangana"},
            new City{Id=2,Name="Pune",StateName="Maharashtra"},
            new City{Id=3,Name="Mumbai",StateName="Maharashtra"},
           new City{Id=4,Name="Bangalore",StateName="Karnataka"},
            new City{Id=5,Name="Nizamabad",StateName="Telangana"},
             new City{Id=6,Name="Vizag",StateName="Andhra Pradesh"}
        };
    }
}
