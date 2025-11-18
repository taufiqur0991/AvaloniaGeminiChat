using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Collections.ObjectModel;
using ChatUI.ViewModels;

namespace ChatUI;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<string> _messages = new();
    private readonly MainWindowViewModel _vm;

    public MainWindow()
    {
        InitializeComponent();
        MessagesList.ItemsSource = _messages;
        _vm = new MainWindowViewModel(_messages);
    }

    private async void OnSendClick(object? sender, RoutedEventArgs e)
    {
        var text = InputBox.Text?.Trim();
        if (string.IsNullOrEmpty(text)) return;

        _messages.Add($"You: {text}");
        InputBox.Text = "";

        var reply = await _vm.SendUserMessageAsync(text);
        _messages.Add($"AI: {reply}");
    }
}
