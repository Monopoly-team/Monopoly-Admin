using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MonopolyAdminPanel.Services;

namespace MonopolyAdminPanel.Views;

public partial class MainWindow : Window
{
    private const int ServerPort = 7777;
    private const string DefaultJournalUrl = "http://127.0.0.1:5172";

    private static readonly HttpClient JournalHealth = new() { Timeout = TimeSpan.FromSeconds(1) };

    private readonly NetworkService _networkService = new();
    private readonly string? _configuredJournalUrl = Environment.GetEnvironmentVariable("MONOPOLY_JOURNAL_URL");

    private Control? _loginContent;
    private Task<bool>? _journalStartup;

    public MainWindow()
    {
        InitializeComponent();

        _loginContent = ViewHost.Content as Control;

        _networkService.ErrorReceived += OnNetworkErrorReceived;
        Opened += (_, _) => _ = EnsureJournalStartedAsync();
    }

    private async void OpenJournal_Click(object? sender, RoutedEventArgs e)
    {
        JournalStatus.Text = "";
        var address = _configuredJournalUrl ?? DefaultJournalUrl;
        if (!Uri.TryCreate(address, UriKind.Absolute, out var url) ||
            string.IsNullOrEmpty(url.Host) ||
            (url.Scheme != Uri.UriSchemeHttp && url.Scheme != Uri.UriSchemeHttps))
        {
            JournalStatus.Text = "Проверьте адрес журнала.";
            return;
        }

        if (!await EnsureJournalStartedAsync())
        {
            JournalStatus.Text = "Не удалось запустить журнал.";
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo(url.AbsoluteUri) { UseShellExecute = true })?.Dispose();
        }
        catch (Win32Exception ex)
        {
            Debug.WriteLine(ex);
            JournalStatus.Text = "Не удалось открыть журнал в браузере.";
        }
    }

    private Task<bool> EnsureJournalStartedAsync()
    {
        if (_configuredJournalUrl is not null)
            return Task.FromResult(true);

        if (_journalStartup is null || _journalStartup.IsCompleted)
            _journalStartup = StartLocalJournalAsync();
        return _journalStartup;
    }

    private static async Task<bool> StartLocalJournalAsync()
    {
        if (await IsJournalReadyAsync())
            return true;

        var directory = Path.Combine(AppContext.BaseDirectory, "JournalWeb");
        var name = OperatingSystem.IsWindows() ? "Monopoly.AdminJournal.Web.exe" : "Monopoly.AdminJournal.Web";
        var executable = Path.Combine(directory, name);
        if (!File.Exists(executable))
            return false;

        try
        {
            using var process = Process.Start(new ProcessStartInfo(executable)
            {
                WorkingDirectory = directory,
                UseShellExecute = false,
                CreateNoWindow = true
            });

            for (var attempt = 0; attempt < 25; attempt++)
            {
                if (await IsJournalReadyAsync())
                    return true;
                if (process?.HasExited == true)
                    return false;
                await Task.Delay(400);
            }
        }
        catch (Win32Exception ex)
        {
            Debug.WriteLine(ex);
        }

        return false;
    }

    private static async Task<bool> IsJournalReadyAsync()
    {
        try
        {
            using var response = await JournalHealth.GetAsync(DefaultJournalUrl + "/health");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return false;
        }
    }

    private async void LoginButton_Click(object? sender, RoutedEventArgs e)
    {
        string ip = GetServerIp();

        if (string.IsNullOrWhiteSpace(ip))
        {
            Debug.WriteLine("IP сервера не введён");
            return;
        }

        try
        {
            await _networkService.ConnectAsync(ip, ServerPort);

            bool accepted = await _networkService.SendConnectRequestAndWaitAnswerAsync();

            if (!accepted)
            {
                _networkService.Disconnect();
                return;
            }

            OpenAdminPanel(ip);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Ошибка подключения к серверу: {ex.Message}");
            _networkService.Disconnect();
        }
    }

    private string GetServerIp()
    {
        var ipTextBox = this.FindControl<TextBox>("IpTextBox");
        return ipTextBox?.Text?.Trim() ?? string.Empty;
    }

    private void OpenAdminPanel(string ip)
    {
        ViewHost.Content = new AdminPanelView(
            _networkService,
            ip,
            ReturnToLogin);
    }

    private void ReturnToLogin()
    {
        _networkService.Disconnect();
        _networkService.ClearCachedState();

        if (_loginContent != null)
            ViewHost.Content = _loginContent;
    }

    private void OnNetworkErrorReceived(string message)
    {
        Debug.WriteLine($"Ошибка сервера: {message}");
    }
}
