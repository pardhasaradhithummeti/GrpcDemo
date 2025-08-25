using Grpc.Core;
using GrpcCityService;
using IndianCity;

namespace GrpcCityService.Services
{
    public class IndianCityService : CityService.CityServiceBase
    {
        private readonly ILogger<IndianCityService> _logger;

        List<City> cityList  = CityData.cityList;
        public IndianCityService(ILogger<IndianCityService> logger)
        {
            _logger = logger;
        }
        private CityResponse MapToReply(City c)
        {
            return new CityResponse
            {
                City = c
            };
        }

        public override async Task<CityResponse> GetCity(CityRequest request, ServerCallContext context)
        {
            int cityId = request.Id;
             var city = cityList.Where(c=>c.Id == cityId).FirstOrDefault();
             if (city == null)
             {
                 throw new RpcException(new Status(StatusCode.NotFound, $"City with Id {request.Id} not found"));
             }
             return new CityResponse {City = city };
            
        }

        public override async Task<ListDataReply> ListData(ListDataRequest request, ServerCallContext context)
        {
            ListDataReply response = null;
            var query = cityList.Where(c => c.StateName == request.State);
            if (query.Count() > 0)
            {
                response = new ListDataReply();
                response.Cities.AddRange(query.Select(MapToReply));
            }
            return response;
        }

        public override async Task<CityResponse> AddCity(CityAddRequest request, ServerCallContext context)
        {
            var lastId = cityList.Max(c => c.Id);
            var city = new City
            {
                Id = lastId + 1,
                Name = request.NewCity.Name,
                StateName = request.NewCity.StateName
            };
            cityList.Add(city);
            return MapToReply(city);
        }
    }
}
