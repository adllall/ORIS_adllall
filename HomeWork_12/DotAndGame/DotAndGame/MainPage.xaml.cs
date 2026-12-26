using System.Collections.ObjectModel;
using DotAndGame.Graphics;
using DotAndGame.Services;
using DotAndGame.Shared;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Graphics;

namespace DotAndGame;

public partial class MainPage : ContentPage
{
    private TcpGameClient? client;
    private readonly GameFieldDrawable gameField = new();
    public ObservableCollection<Player> Players { get; } = new();

    public MainPage()
    {
        InitializeComponent();
        PlayersCollectionView.ItemsSource = Players;
        GameGraphicsView.Drawable = gameField;
    }

    private async void ConnectButton_Clicked(object sender, EventArgs e)
    {
        string name = UserNameEntry.Text?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(name))
        {
            StatusLabel.Text = "Введите имя пользователя.";
            return;
        }

        ConnectButton.IsEnabled = false;
        StatusLabel.Text = "";
        Players.Clear();
        gameField.Points.Clear();
        GameGraphicsView.Invalidate();

        var connection = new TcpGameClient();
        client = connection;
        connection.MessageReceived += message =>
            MainThread.BeginInvokeOnMainThread(() =>
            {
                if (client == connection)
                    ApplyMessage(message);
            });
        connection.Disconnected += status =>
            MainThread.BeginInvokeOnMainThread(() =>
            {
                if (client == connection)
                    ShowLogin(status);
            });

        try
        {
            await connection.ConnectAsync("127.0.0.1", 8888, name);
            if (client != connection)
                return;

            UserNameLabel.Text = $"Пользователь: {name}";
            LoginLayout.IsVisible = false;
            GameLayout.IsVisible = true;
            GameGraphicsView.Invalidate();
        }
        catch (Exception ex)
        {
            if (client == connection)
                ShowLogin($"Ошибка подключения: {ex.Message}");
        }
        finally
        {
            ConnectButton.IsEnabled = true;
        }
    }

    private void ApplyMessage(GameMessage message)
    {
        if (message.Type is "Players" or "GameState")
        {
            Players.Clear();
            foreach (var player in message.Players ?? [])
                Players.Add(player);
        }

        if (message.Type == "GameState")
        {
            gameField.Points.Clear();
            gameField.Points.AddRange(message.Points ?? []);
            GameGraphicsView.Invalidate();
        }
        else if (message.Type == "PointAdded")
        {
            gameField.Points.Add(new GamePoint
            {
                X = message.X,
                Y = message.Y,
                PlayerId = message.PlayerId!,
                Color = message.Color!
            });
            GameGraphicsView.Invalidate();
        }
    }

    private async void GameGraphicsView_StartInteraction(object sender, TouchEventArgs e)
    {
        var connection = client;
        if (connection == null || e.Touches.Length == 0 ||
            GameGraphicsView.Width <= 0 || GameGraphicsView.Height <= 0)
            return;

        PointF touch = e.Touches[0];
        float x = (float)(touch.X / GameGraphicsView.Width);
        float y = (float)(touch.Y / GameGraphicsView.Height);
        if (!float.IsFinite(x) || !float.IsFinite(y) ||
            x < 0 || x > 1 || y < 0 || y > 1)
            return;

        try
        {
            await connection.SendPointAsync(x, y);
        }
        catch (Exception ex)
        {
            if (client == connection)
                ShowLogin($"Ошибка отправки: {ex.Message}");
        }
    }

    private void DisconnectButton_Clicked(object sender, EventArgs e)
    {
        ShowLogin("Вы отключились от сервера.");
    }

    private void ShowLogin(string status)
    {
        CloseConnection();
        GameLayout.IsVisible = false;
        LoginLayout.IsVisible = true;
        Players.Clear();
        gameField.Points.Clear();
        GameGraphicsView.Invalidate();
        StatusLabel.Text = status;
    }

    public void CloseConnection()
    {
        var connection = client;
        client = null;
        connection?.Dispose();
    }
}
