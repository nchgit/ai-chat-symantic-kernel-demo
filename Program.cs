using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using System.Runtime.ConstrainedExecution;

var builder = Kernel.CreateBuilder();

builder.AddOpenAIChatCompletion("gpt-4o-mini", "sk-xxxxx");
//gpt-4o-mini (Highly Recommended for Dev/Testing)
//$5 makes you practically invincible for local development.Cost: $0.15 per million input tokens / $0.60 per million output tokens.  What $5 buys you: Roughly 5 to 6 million tokens.In real terms: That translates to roughly 3,500 to 4,000 dense chat interactions. If you are just testing logic, debugging, and chatting back and forth while coding, $5 could easily last you 2 to 3 months of active daily development.

//gpt-4o (The Flagship Model)
//If you are using the full-scale flagship model for high-end reasoning, coding help, or complex data parsing, the cost jumps, but it’s still highly manageable for a single developer.Cost: $2.50 per million input tokens / $10.00 per million output tokens.  What $5 buys you: Roughly 500,000 tokens (assuming a normal mix of prompt history and responses).In real terms: Around 300 to 400 full chat interactions. Because a chat application sends the entire conversation history back to the API with every new message (so the AI remembers what you said), your input token count grows with long conversations. If you keep your chat sessions short while testing, $5 will comfortably get you through a few weeks of solid debugging and feature building.

Kernel kernel = builder.Build();

var chatService = kernel.GetRequiredService<IChatCompletionService>();

while (true)
{
    Console.Write("User>>");
    var userMessage = Console.ReadLine();

    //var response = chatService.GetStreamingChatMessageContentsAsync(userMessage, kernel:kernel);

    //Console.Write("AI>>");

    //await foreach(var chat in response)
    //{ Console.Write(chat); }

    //Console.WriteLine();
    try
    {
        var response = chatService.GetStreamingChatMessageContentsAsync(userMessage, kernel: kernel);

        Console.Write("AI >> ");
        await foreach (var chat in response)
        {
            Console.Write(chat.Content);
        }
        Console.WriteLine();
    }
    catch (System.ClientModel.ClientResultException ex) when (ex.Message.Contains("429"))
    {
        Console.WriteLine("\n[Error: Hit OpenAI rate limits or insufficient quota. Check your billing dashboard.]");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n[Error: {ex.Message}]");
    }
}