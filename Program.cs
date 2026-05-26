using Microsoft.Extensions.DependencyInjection;
using TestConsoleApplication;

var services = new ServiceCollection();
services.AddHttpClient<ChuckNorrisClient>(c => c.BaseAddress = new Uri("https://api.chucknorris.io/"));
var serviceProvider = services.BuildServiceProvider();

var client = serviceProvider.GetService<ChuckNorrisClient>();

var response = await client.GetRandomJokeAsync();

Console.WriteLine($"Id: {response.Id}");
Console.WriteLine($"Joke: {response.Value}");