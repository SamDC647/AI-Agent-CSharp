using Microsoft.SemanticKernel;

var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
    ?? throw new InvalidOperationException(
        "OPENAI_API_KEY environment variable is not set.");

var builder = Kernel.CreateBuilder();

builder.AddOpenAIChatCompletion(
    modelId: "gpt-5",
    apiKey: apiKey);

var kernel = builder.Build();

Console.WriteLine("use Exit to stop the program");

while (true)
{
    Console.Write("You: ");
    string? userInput = Console.ReadLine();
    
    if (string.IsNullOrWhiteSpace(userInput))
        continue;

    if (userInput.Equals("Exit", StringComparison.OrdinalIgnoreCase))
        break;

    var response = await kernel.InvokePromptAsync(userInput);
    Console.WriteLine($"AI: {response}");
}

