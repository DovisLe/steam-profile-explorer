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