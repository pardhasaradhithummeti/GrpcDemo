using Grpc.Net.Client;
using IndianCity;
using System.ComponentModel.Design;

// gRPC server address (from your server project when you run it)
using var channel = GrpcChannel.ForAddress("https://localhost:44396/");
// Create client from generated code
var client = new CityService.CityServiceClient(channel);

void Menu(){
    Console.WriteLine("1. Get City by Id");
    Console.WriteLine("2. List Cities by State");
    Console.WriteLine("3. Add New City");
    Console.WriteLine("4. Exit");
    Console.Write("Select an option: ");
}

void GetCityById(CityService.CityServiceClient client)
{
    Console.Write("Enter City Id");
    int cityId = Convert.ToInt32(Console.ReadLine());

    var response = client.GetCity(new CityRequest { Id = cityId });

    Console.WriteLine($"City Name: {response.City.Name}");

}

void ListCitiesByState(CityService.CityServiceClient client)
{
    Console.Write("Enter State Name: ");
    string stateName = Console.ReadLine();
    var response = client.ListData(new ListDataRequest { State = stateName });
    if (response.Cities.Count == 0)
    {
        Console.WriteLine($"No cities found in state: {stateName}");
    }
    else
    {
        Console.WriteLine($"Cities in {stateName}:");
        foreach (var cityReply in response.Cities)
        {
            Console.WriteLine($"- {cityReply.City.Name}");
        }
    }
}
void AddNewCity(CityService.CityServiceClient client)
{
    Console.Write("Enter City Name: ");
    string cityName = Console.ReadLine();
    Console.Write("Enter State Name: ");
    string stateName = Console.ReadLine();
    var newCity = new City { Name = cityName, StateName = stateName };
    var response = client.AddCity(new CityAddRequest { NewCity = newCity });
    Console.WriteLine($"Added City: {response.City.Name} with Id: {response.City.Id}");
}


do {
    Menu();
  var choice = Console.ReadLine();
    switch (choice)
    {
        case "1":
            GetCityById(client);
            break;
        case "2":
            ListCitiesByState(client);
            break;
        case "3":
            AddNewCity(client);
            break;
        case "4":
            Console.WriteLine("Exiting...");
            return;
        default:
            Console.WriteLine("Invalid choice. Please try again.");
            break;
    }
} while (true);



