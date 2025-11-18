using System.Collections.ObjectModel;
using Microsoft.SemanticKernel;
using System.Threading.Tasks;

namespace ChatUI.ViewModels;

public class MainWindowViewModel
{

    private readonly ObservableCollection<string> _history;
    private readonly Services.GeminiService _gemini;
    private readonly Kernel _kernel;

    public MainWindowViewModel(ObservableCollection<string> history)
    {
        _history = history;
        _gemini = new Services.GeminiService();        
        _kernel = Kernel.CreateBuilder().Build();
    }

    public async Task<string> SendUserMessageAsync(string userText)
    {
        string template =
@"You are a helpful assistant.
History:
{history}
User: {input}
Assistant:";

        string historyText = string.Join("\n", _history);
        string prompt = template
            .Replace("{history}", historyText)
            .Replace("{input}", userText);

        return await _gemini.GetCompletionAsync(prompt);
    }
}
