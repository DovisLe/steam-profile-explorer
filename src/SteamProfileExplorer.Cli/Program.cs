using Microsoft.Extensions.Configuration;

// Build a configuration that reads from user secrets (stored outside the repo).
IConfiguration config = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();

// "string?" means this can be null, because the key might be missing.
string? apiKey = config["Steam:ApiKey"];

if(string.IsNullOrWhiteSpace(apiKey)){
    Console.WriteLine("Steam API key not found in user secrets. See docs/secrets.md.");
    return;
}

//Prints in console to inform steam API key was found - to prove it loads the length of the key
Console.WriteLine($"Steam API key loaded ({apiKey.Length} characters).");

Console.Write("Enter a SteamID64 : ");
string? steamdid64 = Console.ReadLine();

if (string.IsNullOrWhiteSpace(steamdid64))
{
    Console.WriteLine("No SteamID64 provided. Exiting.");
    return;
}

using HttpClient http = new HttpClient();
http.BaseAddress =new Uri("https://api.steampowered.com/");

//This url contains the key, DO NOT PRINT! -----
string url = $"ISteamUser/GetPlayerSummaries/v2/?key={apiKey}&steamids={steamdid64}";


Console.WriteLine("Calling steam... ");
string jason = await http.GetStringAsync(url);
Console.WriteLine($"Response: {jason}");

